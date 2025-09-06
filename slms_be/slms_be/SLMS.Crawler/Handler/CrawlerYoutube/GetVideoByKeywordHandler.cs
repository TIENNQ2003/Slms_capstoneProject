using MediatR;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using SLMS.Entity.EntityModel;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using StackExchange.Redis;
using Newtonsoft.Json;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawler.Command.PostPromptCommand;
using SLMS.Crawler.Command.Gemini;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Command.Kafka;
using SLMS.Crawler.Helper.Constant.KeywordMatch;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Helper.ApiKey;
using System.Net;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.Encryption;
using SLMS.Crawler.ViewModel.Posts;
using Microsoft.EntityFrameworkCore;

namespace SLMS.Crawler.Handler.CrawlerYoutube
{
    public class GetVideoByKeywordHandler : CrawlerYoutubeBaseHandler, IRequestHandler<GetVideoByKeywordCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly ILogger<GetVideoByKeywordHandler> _logger;
        private readonly CalculateRequestYoutube _calculateRequestYoutube;
        private readonly SendNotification _sendNotification;
        public GetVideoByKeywordHandler(
             IUnitOfWork unitOfWork,
             IHttpContextAccessor httpContext,
             HttpClient httpClient,
             IOptions<YoutubeApiSettings> youtubeApiSettings,
             IOptions<ApiKeyApiSettings> apiKeyApiSettings,
             IOptions<GeminiApiSettings> geminiApiSettings,
             IEventBusProducerService kafkaProducerService,
             IOptions<KafkaSettingsViewModel> kafkaOptions,
             IServiceProvider serviceProvider,
             IConnectionMultiplexer redis,
             ILogger<GetVideoByKeywordHandler> logger,
             CalculateRequestYoutube calculateRequestYoutube,
             CrawlingStatusHelper crawlingStatusHelper,
             SendNotification sendNotification,
             IServiceScopeFactory scopeFactory) :
             base(
                 unitOfWork,
                 httpContext,
                 httpClient,
                 youtubeApiSettings,
                 apiKeyApiSettings,
                 geminiApiSettings,
                 kafkaProducerService,
                 kafkaOptions,
                 serviceProvider,
                 redis,
                 logger,
                 calculateRequestYoutube,
                 crawlingStatusHelper,
                 sendNotification,
                 scopeFactory)
        {
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _crawlingStatusHelper = crawlingStatusHelper;
            _calculateRequestYoutube = calculateRequestYoutube;
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(GetVideoByKeywordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (await ShouldStopCrawlingAsync(request.TopicId))
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    _logger.LogInformation("Topic {TopicId} đã được dừng, bỏ qua YouTube crawling", request.TopicId);
                    return new ResponseViewModel { StatusCode = "200", Message = "Topic đã được dừng" };
                }

                // Khởi tạo biến
                var allPosts = new List<SLMS.Entity.EntityModel.Posts>();
                var postListToCheckSentiment = new List<PostPromptCommand>();

                // Xác định giới hạn posts từ đầu
                int maxPosts = request.MaxPostPerCrawlTopic != null
                    ? int.Parse(request.MaxPostPerCrawlTopic)
                    : 30;

                var topicEntity = await _unitOfWork.Topic.GetById(request.TopicId);
                var geminiApiEntity = await GetAvailableGeminiApiKeyAsync();
                var youtubeApiKey = await GetAvailableYoutubeApiKeyAsync();

                // Kiểm tra Gemini API
                if (geminiApiEntity == null || string.IsNullOrEmpty(geminiApiEntity.ApiKey))
                {
                    return await HandleExpiredApiKeyGemini(request.TopicId, topicEntity.UserId, "Gemini", "Gemini",
                        "Gemini API đã hết hạn. Dừng toàn bộ quá trình thu thập.", resetCount: true);
                }

                // Kiểm tra YouTube API
                if (youtubeApiKey == null || string.IsNullOrEmpty(youtubeApiKey.ApiKey))
                {
                    return await HandleExpiredApiKey(request.TopicId, topicEntity.UserId, "Youtube scraper", "Youtube",
                        "Youtube API đã hết hạn, tiếp tục các platform khác.", decreaseCount: -2);
                }

                var youtubeApiKeyDecrypt = EncryptionHelper.Decrypt(youtubeApiKey.ApiKey, Key, IV);
                var topicKeywordList = _unitOfWork.TopicKeyWord
                    .FindAll(x => x.TopicId == request.TopicId && x.IsActive == true)
                    .ToList();

                var dateThreshold = request.PublishAfter ?? DateTime.UtcNow.AddDays(-7);
                var publishedAfter = dateThreshold.ToString("yyyy-MM-ddTHH:mm:ssZ");

                _logger.LogInformation("Bắt đầu crawling YouTube với giới hạn {maxPosts} posts cho topic {topicId}",
                    maxPosts, request.TopicId);

                // Duyệt qua từng keyword
                foreach (var keywordEntry in topicKeywordList)
                {
                    if (allPosts.Count >= maxPosts)
                    {
                        _logger.LogInformation("Đã đạt giới hạn {maxPosts} posts, dừng crawling", maxPosts);
                        break;
                    }

                    try
                    {
                        var keyword = keywordEntry.Keywords?.Trim();
                        if (string.IsNullOrWhiteSpace(keyword)) continue;

                        var crawlResult = await CrawlKeyword(keyword, youtubeApiKeyDecrypt, publishedAfter,
                            dateThreshold, maxPosts - allPosts.Count, request.TopicId, topicEntity, cancellationToken);

                        if (crawlResult.ShouldStop)
                        {
                            return crawlResult.Response;
                        }

                        if (crawlResult.Posts?.Any() == true)
                        {
                            // Thêm posts mới vào danh sách tổng
                            foreach (var post in crawlResult.Posts)
                            {
                                if (!allPosts.Any(p => p.OriginPostId == post.OriginPostId))
                                {
                                    allPosts.Add(post);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[KeywordProcessing] Error while processing keyword: {Keyword}",
                            keywordEntry.Keywords);
                        continue;
                    }
                }

                _logger.LogInformation("Hoàn thành crawling với {count} posts cho topic {topicId}",
                    allPosts.Count, request.TopicId);

                // Xử lý database operations
                return await ProcessPostsAndReturn(allPosts, request, postListToCheckSentiment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong quá trình crawling YouTube cho topic {topicId}", request.TopicId);
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi thu thập dữ liệu bằng youtube: " + ex.Message
                };
            }
        }

        private async Task<(bool ShouldStop, ResponseViewModel Response, List<SLMS.Entity.EntityModel.Posts> Posts)>
            CrawlKeyword(string keyword, string apiKey, string publishedAfter, DateTime dateThreshold,
            int remainingPosts, Guid topicId, Topics topicEntity, CancellationToken cancellationToken)
        {
            var posts = new List<SLMS.Entity.EntityModel.Posts>();
            var encodedKeyword = Uri.EscapeDataString(keyword);
            string nextPageToken = null;
            bool hasMore = true;
            bool dateValid = true;

            _logger.LogInformation("Crawling keyword: {keyword}, remaining posts: {remaining}", keyword, remainingPosts);

            while (hasMore && dateValid && posts.Count < remainingPosts)
            {
                // Tính toán số lượng cần request
                int postsNeeded = remainingPosts - posts.Count;
                int pageSize = Math.Min(50, postsNeeded); // YouTube API max = 50

                var url = $"{YoutubeBaseUrl}/search?part=snippet&q={encodedKeyword}&publishedAfter={publishedAfter}" +
                          $"&order=date&maxResults={pageSize}&type=video&key={apiKey}";

                if (!string.IsNullOrEmpty(nextPageToken))
                    url += $"&pageToken={nextPageToken}";

                var response = await _httpClient.GetAsync(url, cancellationToken);
                await _calculateRequestYoutube.IncreaseTopicRequest(topicEntity.Id, 100);

                // Kiểm tra lỗi API
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == HttpStatusCode.TooManyRequests)
                    {
                        var errorResponse = await HandleExpiredApiKey(topicId, topicEntity.UserId, "Youtube scraper", "Youtube",
                            "Youtube API đã hết hạn, tiếp tục các platform khác.", decreaseCount: -2);
                        return (true, errorResponse, null);
                    }

                    _logger.LogWarning("YouTube API error: {statusCode} for keyword: {keyword}",
                        response.StatusCode, keyword);
                    break;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(content))
                {
                    _logger.LogWarning("[YouTube API] Empty response for keyword={keyword}. Skipping.", keyword);
                    break;
                }

                var json = JObject.Parse(content);
                var items = json["items"];
                if (items == null || !items.Any())
                {
                    _logger.LogInformation("No more items found for keyword: {keyword}", keyword);
                    break;
                }

                // Lấy thông tin bổ sung
                var enrichmentResult = await EnrichVideoData(items, apiKey, topicEntity, topicId);
                if (enrichmentResult.ShouldStop)
                {
                    return (true, enrichmentResult.Response, null);
                }

                // Xử lý từng video
                foreach (var item in items)
                {
                    if (posts.Count >= remainingPosts) break;

                    var videoId = item["id"]?["videoId"]?.ToString();
                    if (string.IsNullOrEmpty(videoId)) continue;

                    var snippet = item["snippet"];
                    var publishDate = DateTime.Parse(snippet["publishedAt"]?.ToString() ?? DateTime.UtcNow.ToString());

                    // Kiểm tra điều kiện ngày tháng
                    if (publishDate <= dateThreshold)
                    {
                        _logger.LogInformation("Reached date threshold for keyword: {keyword}", keyword);
                        dateValid = false;
                        break;
                    }

                    var post = CreatePostFromVideoItem(item, videoId, snippet, publishDate, topicId,
                        enrichmentResult.StatsMap, enrichmentResult.ChannelThumbnails);

                    posts.Add(post);
                }

                nextPageToken = json["nextPageToken"]?.ToString();
                hasMore = !string.IsNullOrEmpty(nextPageToken) && posts.Count < remainingPosts;

                _logger.LogInformation("Processed page for keyword: {keyword}, posts so far: {count}",
                    keyword, posts.Count);
            }

            return (false, null, posts);
        }

        private async Task<(bool ShouldStop, ResponseViewModel Response, Dictionary<string, JToken> StatsMap,
            Dictionary<string, string> ChannelThumbnails)> EnrichVideoData(JToken items, string apiKey,
            Topics topicEntity, Guid topicId)
        {
            var statsMap = new Dictionary<string, JToken>();
            var channelThumbnails = new Dictionary<string, string>();

            // Lấy video statistics
            var videoIds = items.Select(i => i["id"]?["videoId"]?.ToString())
                               .Where(id => !string.IsNullOrEmpty(id))
                               .ToList();

            if (videoIds.Count > 0)
            {
                var statsResult = await GetVideoStatistics(videoIds, apiKey, topicEntity, topicId);
                if (statsResult.ShouldStop)
                {
                    return (true, statsResult.Response, null, null);
                }
                statsMap = statsResult.StatsMap;
            }

            // Lấy channel thumbnails
            var channelIds = items.Select(i => i["snippet"]?["channelId"]?.ToString())
                                 .Distinct()
                                 .Where(id => !string.IsNullOrEmpty(id))
                                 .ToList();

            if (channelIds.Count > 0)
            {
                var thumbnailResult = await GetChannelThumbnails(channelIds, apiKey, topicEntity, topicId);
                if (thumbnailResult.ShouldStop)
                {
                    return (true, thumbnailResult.Response, null, null);
                }
                channelThumbnails = thumbnailResult.ChannelThumbnails;
            }

            return (false, null, statsMap, channelThumbnails);
        }

        private async Task<(bool ShouldStop, ResponseViewModel Response, Dictionary<string, JToken> StatsMap)>
            GetVideoStatistics(List<string> videoIds, string apiKey, Topics topicEntity, Guid topicId)
        {
            var statsMap = new Dictionary<string, JToken>();
            var statsUrl = $"{YoutubeBaseUrl}/videos?part=statistics&id={string.Join(",", videoIds)}&key={apiKey}";

            var statsRes = await _httpClient.GetAsync(statsUrl);
            await _calculateRequestYoutube.IncreaseTopicRequest(topicEntity.Id, 1);

            if (statsRes.IsSuccessStatusCode)
            {
                var statsJson = JObject.Parse(await statsRes.Content.ReadAsStringAsync());
                statsMap = statsJson["items"]?
                    .ToDictionary(x => x["id"]?.ToString(), x => x["statistics"]) ?? new Dictionary<string, JToken>();
            }
            else if (statsRes.StatusCode == HttpStatusCode.Forbidden || statsRes.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var response = await HandleExpiredApiKey(topicId, topicEntity.UserId, "Youtube scraper", "Youtube",
                    "Youtube API đã hết hạn, tiếp tục các platform khác.", decreaseCount: -2);
                return (true, response, null);
            }

            return (false, null, statsMap);
        }

        private async Task<(bool ShouldStop, ResponseViewModel Response, Dictionary<string, string> ChannelThumbnails)>
            GetChannelThumbnails(List<string> channelIds, string apiKey, Topics topicEntity, Guid topicId)
        {
            var channelThumbnails = new Dictionary<string, string>();
            var channelUrl = $"{YoutubeBaseUrl}/channels?part=snippet&id={string.Join(",", channelIds)}&key={apiKey}";

            var channelRes = await _httpClient.GetAsync(channelUrl);
            await _calculateRequestYoutube.IncreaseTopicRequest(topicEntity.Id, 1);

            if (channelRes.IsSuccessStatusCode)
            {
                var channelJson = JObject.Parse(await channelRes.Content.ReadAsStringAsync());
                foreach (var ch in channelJson["items"] ?? new JArray())
                {
                    var id = ch["id"]?.ToString();
                    var thumb = ch["snippet"]?["thumbnails"]?["default"]?["url"]?.ToString();
                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(thumb))
                        channelThumbnails[id] = thumb;
                }
            }
            else if (channelRes.StatusCode == HttpStatusCode.Forbidden || channelRes.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var response = await HandleExpiredApiKey(topicId, topicEntity.UserId, "Youtube scraper", "Youtube",
                    "Youtube API đã hết hạn, tiếp tục các platform khác.", decreaseCount: -2);
                return (true, response, null);
            }

            return (false, null, channelThumbnails);
        }

        private SLMS.Entity.EntityModel.Posts CreatePostFromVideoItem(JToken item, string videoId, JToken snippet,
            DateTime publishDate, Guid topicId, Dictionary<string, JToken> statsMap,
            Dictionary<string, string> channelThumbnails)
        {
            var stats = statsMap.GetValueOrDefault(videoId);
            var channelId = snippet["channelId"]?.ToString();

            return new SLMS.Entity.EntityModel.Posts
            {
                Id = Guid.NewGuid(),
                OriginPostId = videoId,
                Title = snippet["title"]?.ToString(),
                OriginUrl = $"https://youtube.com/watch?v={videoId}",
                ReactionCount = int.TryParse(stats?["likeCount"]?.ToString(), out var likeCount) ? likeCount : 0,
                PublishDate = publishDate,
                TopicId = topicId,
                Content = "",
                SummaryContent = "",
                ReactionDetail = "",
                SentimentType = Sentiment.Neutral,
                MediaEffectType = MediaEffect.Neutral,
                ReshareCount = 0,
                CommentCount = int.TryParse(stats?["commentCount"]?.ToString(), out var commentCount) ? commentCount : 0,
                ViewCount = int.TryParse(stats?["viewCount"]?.ToString(), out var viewCount) ? viewCount : 0,
                PostPlatform = Platform.Youtube,
                IsActive = true,
                AuthorImageUrl = channelThumbnails.GetValueOrDefault(channelId ?? "")
            };
        }

        private async Task<ResponseViewModel> HandleExpiredApiKey(Guid topicId, Guid userId, string apiKeyNote,
            string apiKeyDisplayName, string message, bool resetCount = false, int decreaseCount = 0)
        {
            var userIds = await _unitOfWork.User.GetQueryable().Where(x => x.IsActive).Select(x => x.Id).ToListAsync();
            //var notification = new ViewModel.Notifications.NotificationKafka
            //{
            //    Title = "Cảnh báo",
            //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
            //    MessageCode = "Notification",
            //    SentDate = DateTime.Now,
            //    NotificationType = NotificationTypeEnum.Alert,
            //    Link = "",
            //    UserIds = new List<Guid> { userId },
            //    Data = "",
            //};

            var apiKeyToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                .FirstOrDefaultAsync(x => x.Note.Equals(apiKeyNote));

            if (apiKeyToUpdate != null && apiKeyToUpdate.Status != ApikeyStatus.Exceeded)
            {
                apiKeyToUpdate.Status = ApikeyStatus.Exceeded;
                _unitOfWork.ApiKey.Update(apiKeyToUpdate);
                await _unitOfWork.CommitAsync();
            }

            if (resetCount)
            {
                await _crawlingStatusHelper.ResetCrawlCountAndUpdateTopicStatusAsync(topicId);
            }
            else if (decreaseCount != 0)
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(topicId, decreaseCount);
            }

            //await _sendNotification.SendNotificationToUser(notification);

            return new ResponseViewModel
            {
                StatusCode = "429",
                Message = message
            };
        }

        private async Task<ResponseViewModel> HandleExpiredApiKeyGemini(Guid topicId, Guid userId, string apiKeyNote,
           string apiKeyDisplayName, string message, bool resetCount = false, int decreaseCount = 0)
        {
            var userIds = await _unitOfWork.User.GetQueryable().Where(x => x.IsActive && (x.IsAdmin == true || x.Id == userId)).Select(x => x.Id).ToListAsync();
            var notification = new ViewModel.Notifications.NotificationKafka
            {
                Title = "Cảnh báo",
                Message = $"Gemini api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                MessageCode = "Notification",
                SentDate = DateTime.Now,
                NotificationType = NotificationTypeEnum.Alert,
                Link = "",
                UserIds = userIds,
                Data = "",
            };

            var apiKeyToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                .FirstOrDefaultAsync(x => x.Note.Equals(apiKeyNote));

            if (apiKeyToUpdate != null && apiKeyToUpdate.Status != ApikeyStatus.Exceeded)
            {
                apiKeyToUpdate.Status = ApikeyStatus.Exceeded;
                _unitOfWork.ApiKey.Update(apiKeyToUpdate);
                await _unitOfWork.CommitAsync();
            }

            if (resetCount)
            {
                await _crawlingStatusHelper.ResetCrawlCountAndUpdateTopicStatusAsync(topicId);
            }
            else if (decreaseCount != 0)
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(topicId, decreaseCount);
            }

            await _sendNotification.SendNotificationToUser(notification);

            return new ResponseViewModel
            {
                StatusCode = "429",
                Message = message
            };
        }
        private async Task<ResponseViewModel> ProcessPostsAndReturn(List<SLMS.Entity.EntityModel.Posts> allPosts,
            GetVideoByKeywordCommand request, List<PostPromptCommand> postListToCheckSentiment)
        {
            if (!allPosts.Any())
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Không tìm thấy video nào phù hợp",
                    Data = new List<PostViewModel>()
                };
            }

            var originPostIds = allPosts.Select(p => p.OriginPostId).ToList();
            var existingPosts = _unitOfWork.Post
                .FindAll(p => originPostIds.Contains(p.OriginPostId) && p.TopicId == request.TopicId)
                .ToList();

            var postsToInsert = new List<SLMS.Entity.EntityModel.Posts>();
            var postsToUpdate = new List<SLMS.Entity.EntityModel.Posts>();
            var postIds = new List<Guid>();

            foreach (var post in allPosts)
            {
                var existing = existingPosts.FirstOrDefault(p =>
                    p.OriginPostId == post.OriginPostId && p.TopicId == post.TopicId);

                if (existing != null)
                {
                    // Update existing post
                    existing.ReactionCount = post.ReactionCount;
                    existing.CommentCount = post.CommentCount;
                    existing.ViewCount = post.ViewCount;
                    existing.AuthorImageUrl = post.AuthorImageUrl;

                    postsToUpdate.Add(existing);
                    postIds.Add(existing.Id);
                    postListToCheckSentiment.Add(new PostPromptCommand
                    {
                        Id = existing.Id,
                        Content = post.Title ?? string.Empty
                    });
                }
                else
                {
                    // Insert new post
                    postsToInsert.Add(post);
                    postIds.Add(post.Id);
                    postListToCheckSentiment.Add(new PostPromptCommand
                    {
                        Id = post.Id,
                        Content = post.Title ?? string.Empty
                    });
                }
            }

            // Database operations
            if (postsToInsert.Any())
            {
                _unitOfWork.Post.Insert(postsToInsert);
                await _unitOfWork.CommitAsync();
            }
            if (postsToUpdate.Any())
            {
                _unitOfWork.Post.Update(postsToUpdate);
                await _unitOfWork.CommitAsync();
            }

            // Kafka operations
            if (postIds.Any())
            {
                var cmd = new CrawlerCommentCommand
                {
                    PostIds = postIds,
                    Platform = Platform.Youtube,
                    TopicId = request.TopicId,
                    MaxCommentPerPost = request.MaxCommentPerPost,
                };
                string json = JsonConvert.SerializeObject(cmd);
                await _kafkaProducerService.PublishRadomAsync(_kafka.CommentCrawl, json);
            }
            else
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
            }

            if (postListToCheckSentiment.Any())
            {
                var cmdSentimentPost = new GetSentimentPostCommand
                {
                    ListPostPromptCommand = postListToCheckSentiment,
                    TopicId = request.TopicId,
                };
                string jsonSentimentPost = JsonConvert.SerializeObject(cmdSentimentPost);
                await _kafkaProducerService.PublishRadomAsync(_kafka.SentimentPostTriggerYoutube, jsonSentimentPost);
            }
            else
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
            }

            var viewModelList = allPosts.Select(p => new PostViewModel
            {
                OriginPostId = p.OriginPostId,
                Title = p.Title,
                OriginUrl = p.OriginUrl,
                ReactionCount = p.ReactionCount,
                PublishDate = p.PublishDate
            }).ToList();

            return new ResponseViewModel
            {
                StatusCode = "200",
                Data = viewModelList
            };
        }
    }
}