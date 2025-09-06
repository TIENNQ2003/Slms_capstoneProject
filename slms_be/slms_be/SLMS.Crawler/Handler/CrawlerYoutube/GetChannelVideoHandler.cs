using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Command.Gemini;
using SLMS.Crawler.Command.Kafka;
using SLMS.Crawler.Command.PostPromptCommand;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.Constant.KeywordMatch;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Encryption;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System.Net;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler.CrawlerYoutube
{
    public class GetChannelVideoHandler : CrawlerYoutubeBaseHandler, IRequestHandler<GetChannelCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly ILogger<GetChannelVideoHandler> _logger;
        private readonly CalculateRequestYoutube _calculateRequestYoutube;
        private readonly SendNotification _sendNotification;

        public GetChannelVideoHandler(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            HttpClient httpClient,
            IOptions<YoutubeApiSettings> youtubeApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IEventBusProducerService kafkaProducerService,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IServiceProvider serviceProvider,
            IConnectionMultiplexer redis,
            ILogger<GetChannelVideoHandler> logger,
            CalculateRequestYoutube calculateRequestYoutube,
            CrawlingStatusHelper crawlingStatusHelper,
            SendNotification sendNotification, IServiceScopeFactory scopeFactory) :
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
                sendNotification, scopeFactory)
        {
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _crawlingStatusHelper = crawlingStatusHelper;
            _calculateRequestYoutube = calculateRequestYoutube;
            _sendNotification = sendNotification;
        }
        public async Task<ResponseViewModel> Handle(GetChannelCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // ✅ KIỂM TRA TOPIC STATUS - KHÔNG trừ Redis
                if (await ShouldStopCrawlingAsync(request.TopicId))
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    _logger.LogInformation("Topic {TopicId} đã được dừng, bỏ qua YouTube crawling", request.TopicId);
                    return new ResponseViewModel { StatusCode = "200", Message = "Topic đã được dừng" };
                }

                var topicEntity = await _unitOfWork.Topic.GetById(request.TopicId);
                var objectEntity = request.ObjectId.HasValue
                  ? await _unitOfWork.Object.GetById(request.ObjectId.Value)
                  : null;

                var keywordList = (_unitOfWork.TopicKeyWord
                    .FindAll(x => x.TopicId == request.TopicId && x.IsActive == true))
                    .ToList()
                    .Select(y => y.Keywords?.ToLower())
                    .Where(k => !string.IsNullOrWhiteSpace(k))
                    .ToList();

                var geminiApiEntity = await GetAvailableGeminiApiKeyAsync();
                var apiKeyEntity = await GetAvailableYoutubeApiKeyAsync();

                if (geminiApiEntity == null || string.IsNullOrEmpty(geminiApiEntity.ApiKey))
                {
                    var userIds = await _unitOfWork.User.GetQueryable().Where(x => x.IsActive && (x.IsAdmin == true || x.Id == topicEntity.UserId)).Select(x => x.Id).ToListAsync();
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
                    var geminiToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                   .FirstOrDefaultAsync(x => x.Note.Equals("Gemini"));

                    if (geminiToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        geminiToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(geminiToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    await _crawlingStatusHelper.ResetCrawlCountAndUpdateTopicStatusAsync(request.TopicId);
                    await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Gemini API đã hết hạn. Dừng toàn bộ quá trình thu thập."
                    };
                }

                if (apiKeyEntity == null || string.IsNullOrEmpty(apiKeyEntity.ApiKey))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topicEntity.UserId },
                    //    Data = "",
                    //};
                    var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                   .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                    if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(youtubeToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    //await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                    };
                }

                // ✅ MAIN CRAWLING LOGIC
                var youtubeApiKeyDecrypt = EncryptionHelper.Decrypt(apiKeyEntity.ApiKey, Key, IV);
                var result = new List<Posts>();
                var postListToCheckSentiment = new List<PostPromptCommand>();
                var postIdsToCrawlComment = new List<Guid>();

                string? resolvedChannelId = await extractChannelId(youtubeApiKeyDecrypt, topicEntity.Id, objectEntity?.Url);
                if (resolvedChannelId.Equals("Exceeded"))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topicEntity.UserId },
                    //    Data = "",
                    //};
                    var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                   .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                    if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(youtubeToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    //await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                    };
                }
                var allSearchItems = new List<JToken>();
                string? nextPageToken = null;

                bool crawlSuccess = false;
                int videosProcessed = 0;
                var dateAfter = request.PublishAfter?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
                try
                {
                    do
                    {
                        var url = $"{YoutubeBaseUrl}/search?part=snippet&channelId={resolvedChannelId}&publishedAfter={dateAfter}&order=date&maxResults=50&type=video&key={youtubeApiKeyDecrypt}";
                        if (!string.IsNullOrEmpty(nextPageToken))
                            url += $"&pageToken={nextPageToken}";

                        var response = await _httpClient.GetAsync(url, cancellationToken);
                        if (!response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.Forbidden)
                            {
                                //var notification = new ViewModel.Notifications.NotificationKafka
                                //{
                                //    Title = "Cảnh báo",
                                //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                //    MessageCode = "Notification",
                                //    SentDate = DateTime.Now,
                                //    NotificationType = NotificationTypeEnum.Alert,
                                //    Link = "",
                                //    UserIds = new List<Guid> { topicEntity.UserId },
                                //    Data = "",
                                //};
                                var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                               .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                                if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                                {
                                    youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                                    _unitOfWork.ApiKey.Update(youtubeToUpdate);
                                    await _unitOfWork.CommitAsync();
                                }
                                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                                //await _sendNotification.SendNotificationToUser(notification);
                                return new ResponseViewModel
                                {
                                    StatusCode = "429",
                                    Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                                };
                            }
                            else
                            {
                                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                                return new ResponseViewModel
                                {
                                    StatusCode = "500",
                                    Message = "Lỗi hệ thống api."
                                };
                            }
                        }

                        await _calculateRequestYoutube.IncreaseTopicRequest(topicEntity.Id, 100);
                        var json = JObject.Parse(await response.Content.ReadAsStringAsync());
                        var items = json["items"];
                        if (items != null) allSearchItems.AddRange(items);
                        nextPageToken = json["nextPageToken"]?.ToString();
                    } while (!string.IsNullOrEmpty(nextPageToken));

                    var filteredItems = allSearchItems
                        .Where(item => KeywordMatch.IsFuzzyMatch(item["snippet"]?["title"]?.ToString(), keywordList))
                        .ToList();

                    if (!string.IsNullOrEmpty(request.MaxPostPerObject) &&
                        int.TryParse(request.MaxPostPerObject, out var maxLimit))
                    {
                        filteredItems = filteredItems.Take(maxLimit).ToList();
                    }

                    var videoIds = filteredItems.Select(i => i["id"]?["videoId"]?.ToString()).Where(id => !string.IsNullOrEmpty(id)).ToList();

                    var statsMap = new Dictionary<string, JToken>();
                    if (videoIds.Count > 0)
                    {
                        var statsUrl = $"{YoutubeBaseUrl}/videos?part=statistics&id={string.Join(",", videoIds)}&key={youtubeApiKeyDecrypt}";
                        var statsRes = await _httpClient.GetAsync(statsUrl);
                        if (statsRes.IsSuccessStatusCode)
                        {
                            await _calculateRequestYoutube.IncreaseTopicRequest(topicEntity.Id, 1);
                            var statsJson = JObject.Parse(await statsRes.Content.ReadAsStringAsync());
                            statsMap = statsJson["items"]?.ToDictionary(x => x["id"]?.ToString(), x => x["statistics"]) ?? new();
                        }
                        else if (statsRes.StatusCode == HttpStatusCode.Forbidden || statsRes.StatusCode == HttpStatusCode.TooManyRequests)
                        {
                            //var notification = new ViewModel.Notifications.NotificationKafka
                            //{
                            //    Title = "Cảnh báo",
                            //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                            //    MessageCode = "Notification",
                            //    SentDate = DateTime.Now,
                            //    NotificationType = NotificationTypeEnum.Alert,
                            //    Link = "",
                            //    UserIds = new List<Guid> { topicEntity.UserId },
                            //    Data = "",
                            //};
                            var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                           .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                            if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                            {
                                youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                                _unitOfWork.ApiKey.Update(youtubeToUpdate);
                                await _unitOfWork.CommitAsync();
                            }
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                            //await _sendNotification.SendNotificationToUser(notification);
                            return new ResponseViewModel
                            {
                                StatusCode = "429",
                                Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                            };
                        }
                        else
                        {
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                            return new ResponseViewModel
                            {
                                StatusCode = "500",
                                Message = "Lỗi hệ thống api."
                            };
                        }
                    }

                    // 🖼️ Lấy avatar kênh (tốn 1 unit cho request)
                    var channelThumbnails = new Dictionary<string, string>();
                    var channelIds = filteredItems.Select(i => i["snippet"]?["channelId"]?.ToString()).Distinct().ToList();
                    if (channelIds.Count > 0)
                    {
                        var channelUrl = $"{YoutubeBaseUrl}/channels?part=snippet&id={string.Join(",", channelIds)}&key={youtubeApiKeyDecrypt}";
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
                            //var notification = new ViewModel.Notifications.NotificationKafka
                            //{
                            //    Title = "Cảnh báo",
                            //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                            //    MessageCode = "Notification",
                            //    SentDate = DateTime.Now,
                            //    NotificationType = NotificationTypeEnum.Alert,
                            //    Link = "",
                            //    UserIds = new List<Guid> { topicEntity.UserId },
                            //    Data = "",
                            //};
                            var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                           .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                            if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                            {
                                youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                                _unitOfWork.ApiKey.Update(youtubeToUpdate);
                                await _unitOfWork.CommitAsync();
                            }
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                            //await _sendNotification.SendNotificationToUser(notification);
                            return new ResponseViewModel
                            {
                                StatusCode = "429",
                                Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                            };
                        }
                        else
                        {
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                            return new ResponseViewModel
                            {
                                StatusCode = "500",
                                Message = "Lỗi hệ thống api."
                            };
                        }
                    }

                    foreach (var item in filteredItems)
                    {
                        try
                        {
                            var videoId = item["id"]?["videoId"]?.ToString();
                            if (string.IsNullOrEmpty(videoId)) continue;

                            var snippet = item["snippet"];
                            var stats = statsMap.GetValueOrDefault(videoId);
                            var channelId = snippet["channelId"]?.ToString();

                            var video = new VideoYoutubeViewModel
                            {
                                VideoId = videoId,
                                Title = snippet["title"]?.ToString(),
                                Link = $"https://youtube.com/watch?v={videoId}",
                                PublishedAt = DateTime.Parse(snippet["publishedAt"]?.ToString() ?? DateTime.UtcNow.ToString()),
                                ViewCount = int.TryParse(stats?["viewCount"]?.ToString(), out var v) ? v : 0,
                                ReactionCount = int.TryParse(stats?["likeCount"]?.ToString(), out var l) ? l : 0,
                                CommentCount = int.TryParse(stats?["commentCount"]?.ToString(), out var c) ? c : 0,
                                ChannelId = channelId,
                                AuthorImageUrl = channelThumbnails.GetValueOrDefault(channelId ?? "")
                            };

                            var post = await InsertOrUpdatePost(topicEntity.UserId, video, topicEntity.Id, objectEntity);
                            result.Add(post);
                            postIdsToCrawlComment.Add(post.Id);
                            postListToCheckSentiment.Add(new PostPromptCommand { Id = post.Id, Content = post.Title ?? "" });
                        }
                        catch (Exception ex)
                        {
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                            _logger.LogError(ex, "[YouTube Item Error]");
                            continue;
                        }
                    }

                    crawlSuccess = true;
                }
                catch (HttpRequestException ex) when (ex.Message.Contains("429") || ex.Message.Contains("403"))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topicEntity.UserId },
                    //    Data = "",
                    //};
                    var youtubeToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                   .FirstOrDefaultAsync(x => x.Note.Equals("Youtube scraper"));

                    if (youtubeToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        youtubeToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(youtubeToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    //await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                    };
                }
                catch (Exception ex)
                {
                    // ✅ LỖI HỆ THỐNG NGHIÊM TRỌNG -> trừ Redis
                    _logger.LogError(ex, "System error in YouTube crawling for Topic {TopicId}", request.TopicId);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return new ResponseViewModel { StatusCode = "500", Message = "Lỗi hệ thống: " + ex.Message };
                }

                if (crawlSuccess)
                {
                    if (postIdsToCrawlComment.Any())
                    {
                        // ✅ CÓ POST ĐỂ CRAW COMMENT -> gửi Kafka, KHÔNG trừ Redis
                        var commentCmd = new CrawlerCommentCommand
                        {
                            PostIds = postIdsToCrawlComment,
                            Platform = Platform.Youtube,
                            TopicId = request.TopicId,
                            MaxCommentPerPost = request.MaxCommentPerPost
                        };
                        await _kafkaProducerService.PublishRadomAsync(_kafka.CommentCrawl, JsonConvert.SerializeObject(commentCmd));

                        _logger.LogInformation("Sent {Count} posts to comment crawling for Topic {TopicId}",
                            postIdsToCrawlComment.Count, request.TopicId);
                    }
                    else
                    {
                        // ✅ KHÔNG CÓ POST NÀO -> trừ Redis vì không có gì để xử lý tiếp
                        _logger.LogInformation("No posts found for Topic {TopicId}, completing immediately", request.TopicId);
                        await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    }

                    // ✅ SENTIMENT POST - chỉ gửi nếu có post, không cần trừ Redis ở đây
                    if (postListToCheckSentiment.Any())
                    {
                        var sentimentCmd = new GetSentimentPostCommand
                        {
                            TopicId = request.TopicId,
                            ListPostPromptCommand = postListToCheckSentiment
                        };
                        await _kafkaProducerService.PublishRadomAsync(_kafka.SentimentPostTriggerYoutube, JsonConvert.SerializeObject(sentimentCmd));

                        _logger.LogInformation("Sent {Count} posts to sentiment analysis for Topic {TopicId}",
                            postListToCheckSentiment.Count, request.TopicId);
                    }
                    else
                    {
                        Console.WriteLine($"[Skip] No new comments for post , skipping sentiment trigger.");
                        await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    }
                }

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel { StatusCode = "500", Message = "Có lỗi đã xảy ra khi thu thập dữ liệu bằng youtube.", Data = ex.Message };
            }
        }
    }
}