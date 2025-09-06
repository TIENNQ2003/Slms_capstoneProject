using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Command.Kafka;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.Constant.CrawTiktok;
using SLMS.Crawler.ViewModel;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.Command.PostPromptCommand;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Video;
using SLMS.Crawler.Command.Gemini;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Command.Kafka;
using SLMS.Crawler.Helper.Constant.KeywordMatch;
using SLMS.Crawler.ViewModel.CrawlerTiktok.Video.TiktokUserVideo;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.RequestTiktok;
using System.Net;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.Encryption;
using Training.Data.Infrastructure.Implementation;
//using SLMS.Crawler.Helper.CheckAndDecreaseBalance;
//using SLMS.Crawler.Helper.CalculateCostCrawler;

namespace SLMS.Crawler.Handler.CrawlerTiktok
{
    public class GetTiktokUserVideoHandler : CrawlerTiktokBaseHandler, IRequestHandler<GetUserVideosCommand, ResponseViewModel>
    {
        private readonly IMapper _mapper;
        private readonly ILogger<GetTiktokUserVideoHandler> _logger;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly CalculateRequestTiktok _calculateRequestTiktok;
        private readonly SendNotification _sendNotification;
        public GetTiktokUserVideoHandler(
            IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IOptions<TiktokApiSettings> tiktokApiSettings,
            IMapper mapper,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IConnectionMultiplexer redis,
            ILogger<GetTiktokUserVideoHandler> logger,
            IEventBusProducerService kafkaProducerService, IOptions<KafkaSettingsViewModel> kafkaOptions,
            CrawlingStatusHelper crawlingStatusHelper,
            CalculateRequestTiktok calculateRequestTiktok,
            SendNotification sendNotification
            ) : base(unitOfWork, httpClient, apiKeyApiSettings, tiktokApiSettings, geminiApiSettings, redis, crawlingStatusHelper, sendNotification, logger)
        {
            _mapper = mapper;
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _crawlingStatusHelper = crawlingStatusHelper;
            _calculateRequestTiktok = calculateRequestTiktok;
            _sendNotification = sendNotification;
        }
        public async Task<ResponseViewModel> Handle(GetUserVideosCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (await ShouldStopCrawlingAsync(request.TopicId))
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    return new ResponseViewModel { StatusCode = "200", Message = "Topic đã được dừng" };
                }

                var allPosts = new List<SLMS.Entity.EntityModel.Posts>();
                var objectEntity = await _unitOfWork.Object.GetById(request.ObjectId);
                var topicEntity = await _unitOfWork.Topic.GetById(request.TopicId);
                var geminiApiEntity = await GetAvailableGeminiApiKeyAsync();
                var tiktokApiKey = await GetAvailableTiktokApiKeyAsync();
                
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
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Gemini API đã hết hạn. Dừng toàn bộ quá trình thu thập."
                    };
                }

                if (tiktokApiKey == null || string.IsNullOrEmpty(tiktokApiKey.ApiKey))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Tiktok api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topicEntity.UserId },
                    //    Data = "",
                    //};
                    var tiktokUpdate = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Tiktok scraper"));
                    if (tiktokUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        tiktokUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(tiktokUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    //await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "TikTok API đã hết hạn. Bỏ qua TikTok, tiếp tục các platform khác."
                    };
                }
                var tiktokApiKeyDecrypt = EncryptionHelper.Decrypt(tiktokApiKey.ApiKey, Key, IV);
                var secObjectId = Uri.EscapeDataString(objectEntity.SecObjectId);
                string postCount = (!string.IsNullOrEmpty(request.MaxPostPerObject) && int.TryParse(request.MaxPostPerObject, out _))
                ? request.MaxPostPerObject
                : "1000";
                string apiUrlBase = $"https://tiktok-api23.p.rapidapi.com/api/user/posts?secUid={secObjectId}&count={postCount}";
                var postListToCheckSentiment = new List<PostPromptCommand>();
                string maxCursor = null;
                bool hasMore = true;
                bool dateValid = true;
                var dateThreshold = request.PublishDateAfter;
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var topicKeywordList = _unitOfWork.TopicKeyWord.FindAll(x => x.TopicId == request.TopicId && x.IsActive == true).ToList();
                while (hasMore && dateValid)
                {
                    try
                    {
                        string apiUrl = apiUrlBase;
                        if (maxCursor != null)
                        {
                            apiUrl += $"&cursor={maxCursor}";
                        }
                        var httpRequest = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                        httpRequest.Headers.Add("x-rapidapi-host", HostForSearch);
                        httpRequest.Headers.Add("x-rapidapi-key", tiktokApiKeyDecrypt);

                        var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                        await _calculateRequestTiktok.IncreaseTopicRequest(request.TopicId, 1);
                        if (!response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                            {
                                //var notification = new ViewModel.Notifications.NotificationKafka
                                //{
                                //    Title = "Cảnh báo",
                                //    Message = $"Tiktok api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                //    MessageCode = "Notification",
                                //    SentDate = DateTime.Now,
                                //    NotificationType = NotificationTypeEnum.Alert,
                                //    Link = "",
                                //    UserIds = new List<Guid> { topicEntity.UserId },
                                //    Data = "",
                                //};
                                var tiktokUpdate = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Tiktok scraper"));
                                if (tiktokUpdate.Status != ApikeyStatus.Exceeded)
                                {
                                    tiktokUpdate.Status = ApikeyStatus.Exceeded;
                                    _unitOfWork.ApiKey.Update(tiktokUpdate);
                                    await _unitOfWork.CommitAsync();
                                }
                                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                                //await _sendNotification.SendNotificationToUser(notification);
                                return new ResponseViewModel
                                {
                                    StatusCode = "429",
                                    Message = "TikTok API đã hết hạn. Bỏ qua TikTok, tiếp tục các platform khác."
                                };
                            }
                        }
                        if (response.StatusCode == HttpStatusCode.NoContent) // hoặc (int)response.StatusCode == 429
                        {
                            _logger.LogWarning("[TikTok API] NoContent response for secUid={0}, retrying with fresh secUid from URL...", secObjectId);
                            var secCuId = await getSecurityObjectId(objectEntity.Url);
                            await _calculateRequestTiktok.IncreaseTopicRequest(request.TopicId, 1);
                            if (secCuId != null)
                            {
                                var secObjectIdRetry = Uri.EscapeDataString(secCuId);
                                string retryUrl = $"https://tiktok-api23.p.rapidapi.com/api/user/posts?secUid={secObjectIdRetry}&count={postCount}";
                                var retryRequest = new HttpRequestMessage(HttpMethod.Get, retryUrl);
                                httpRequest.Headers.Add("x-rapidapi-host", HostForSearch);
                                httpRequest.Headers.Add("x-rapidapi-key", tiktokApiKeyDecrypt);
                                response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                                await _calculateRequestTiktok.IncreaseTopicRequest(request.TopicId, 1);
                                if (response.StatusCode == HttpStatusCode.NoContent || response.StatusCode == HttpStatusCode.TooManyRequests) // hoặc (int)response.StatusCode == 429
                                {
                                    break;
                                }
                            }
                            else
                            {
                                _logger.LogWarning("[TikTok API] Retry with fresh secUid failed: {StatusCode}", secCuId);
                                break;
                            }
                        }
                        var content = await response.Content.ReadAsStringAsync(cancellationToken);
                        if (string.IsNullOrWhiteSpace(content))
                        {
                            _logger.LogWarning("[TikTok API] Empty response for secUid={secObjectId}. Skipping this iteration.");
                            break; // hoặc continue, tùy logic bạn mong muốn
                        }
                        var apiResponse = System.Text.Json.JsonSerializer.Deserialize<TiktokUserVideoResponse>(content, options);
                        var videos = apiResponse?.Data?.ItemList;
                        if (videos == null || !videos.Any())
                        {
                            // No videos, stop looping
                            break;
                        }
                        if (maxCursor == null)
                        {
                            var first3Videos = videos.Take(3);

                            foreach (var v in first3Videos)
                            {
                                var publishDate = DateTimeOffset.FromUnixTimeSeconds(v.CreateTime).DateTime;

                                if (publishDate <= dateThreshold)
                                    continue;

                                bool matched = topicKeywordList.Any(keyword =>
                                {
                                    if (string.IsNullOrWhiteSpace(keyword.Keywords)) return true;

                                    var keywords = keyword.Keywords.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                                   .Select(k => k.Trim()).ToList();
                                    return KeywordMatch.IsFuzzyMatch(v.Desc, keywords); // có thể giảm threshold xuống nếu muốn rộng hơn
                                });
                                if (!matched)
                                    continue;
                                var post = new SLMS.Entity.EntityModel.Posts
                                {
                                    Id = Guid.NewGuid(),
                                    OriginPostId = v.Id,
                                    Title = v.Desc,
                                    OriginUrl = $"https://www.tiktok.com/@{v.Author?.UniqueId}/video/{v.Id}",
                                    ReactionCount = v.Stats?.DiggCount ?? 0,
                                    PublishDate = publishDate,
                                    TopicId = request.TopicId,
                                    ObjectId = request.ObjectId,
                                    Content = "",
                                    SummaryContent = "",
                                    ReactionDetail = "",
                                    SentimentType = Sentiment.Neutral,
                                    MediaEffectType = MediaEffect.Neutral,
                                    ReshareCount = v.Stats.ShareCount,
                                    CommentCount = v.Stats.CommentCount,
                                    ViewCount = v.Stats.PlayCount,
                                    MediaEffectSummary = "",
                                    PostPlatform = Platform.Tiktok,
                                    IsActive = true,
                                    AuthorImageUrl = v.Author.AvatarThumb,
                                    CreatedBy = topicEntity.UserId

                                };
                                if (!allPosts.Any(p => p.OriginPostId == post.OriginPostId))
                                {
                                    allPosts.Add(post);
                                }
                            }

                            videos = videos.Skip(3).ToList();
                        }
                        // Map videos to your Posts entity
                        foreach (var v in videos)
                        {
                            var publishDate = DateTimeOffset.FromUnixTimeSeconds(v.CreateTime).DateTime;
                            if (publishDate <= dateThreshold)
                            {
                                dateValid = false;
                                break; // thoát khỏi foreach
                            }
                            bool matched = topicKeywordList.Any(keyword =>
                            {
                                if (string.IsNullOrWhiteSpace(keyword.Keywords)) return true;

                                var keywords = keyword.Keywords.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                               .Select(k => k.Trim()).ToList();
                                return KeywordMatch.IsFuzzyMatch(v.Desc, keywords); // có thể giảm threshold xuống nếu muốn rộng hơn
                            });
                            if (!matched)
                                continue;
                            var post = new SLMS.Entity.EntityModel.Posts
                            {
                                Id = Guid.NewGuid(),
                                OriginPostId = v.Id,
                                Title = v.Desc,
                                OriginUrl = $"https://www.tiktok.com/@{v.Author?.UniqueId}/video/{v.Id}",
                                ReactionCount = v.Stats?.DiggCount ?? 0,
                                PublishDate = DateTimeOffset.FromUnixTimeSeconds(v.CreateTime).DateTime,
                                TopicId = request.TopicId,
                                ObjectId = request.ObjectId,
                                Content = "",
                                SummaryContent = "",
                                ReactionDetail = "",
                                SentimentType = Sentiment.Neutral,
                                MediaEffectType = MediaEffect.Neutral,
                                ReshareCount = v.Stats.ShareCount,
                                CommentCount = v.Stats.CommentCount,
                                ViewCount = v.Stats.PlayCount,
                                //MediaEffectSummary = "",
                                PostPlatform = Platform.Tiktok,
                                IsActive = true,
                                AuthorImageUrl = v.Author.AvatarThumb,
                                CreatedBy = topicEntity.UserId
                            };
                            if (!allPosts.Any(p => p.OriginPostId == post.OriginPostId))
                            {
                                allPosts.Add(post);
                            }
                        }

                        // Update cursor and hasMore for next loop
                        maxCursor = apiResponse?.Data?.Cursor;
                        hasMore = (bool)(apiResponse?.Data?.HasMore);
                    }
                    catch (Exception ex)
                    {
                        await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                        _logger.LogError(ex, "[TikTok API] Error while fetching data for user {Username}", objectEntity.Name);
                        continue;
                    }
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
                        existing.ReactionDetail = post.ReactionDetail;
                        existing.ReactionCount = post.ReactionCount;
                        existing.ReshareCount = post.ReshareCount;
                        existing.CommentCount = post.CommentCount;
                        existing.ViewCount = post.ViewCount;
                        existing.AuthorImageUrl = post.AuthorImageUrl;
                        postsToUpdate.Add(existing);
                        postIds.Add(existing.Id); // gắn vào map
                        postListToCheckSentiment.Add(new PostPromptCommand
                        {
                            Id = existing.Id,
                            Content = post.Title ?? string.Empty
                        });
                    }
                    else
                    {
                        var cmd = new Entity.EntityModel.Posts
                        {
                            Id = post.Id,
                            OriginPostId = post.OriginPostId,
                            Title = post.Title,
                            OriginUrl = post.OriginUrl,
                            ReactionCount = post.ReactionCount,
                            PublishDate = post.PublishDate,
                            TopicId = post.TopicId,
                            ObjectId = post.ObjectId,
                            Content = post.Content,
                            SummaryContent = post.SummaryContent,
                            ReactionDetail = post.ReactionDetail,
                            SentimentType = post.SentimentType,
                            MediaEffectType = post.MediaEffectType,
                            ReshareCount = post.ReshareCount,
                            CommentCount = post.CommentCount,
                            ViewCount = post.ViewCount,
                            // MediaEffectSummary = post.MediaEffectSummary,
                            PostPlatform = post.PostPlatform,
                            AuthorImageUrl = post.AuthorImageUrl,
                            CreatedBy = post.CreatedBy
                        };
                        postsToInsert.Add(cmd);
                        postIds.Add(post.Id); // vẫn dùng post mới
                        postListToCheckSentiment.Add(new PostPromptCommand
                        {
                            Id = post.Id,
                            Content = post.Title ?? string.Empty
                        });
                    }
                }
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
                if (postIds.Any())
                {
                    var cmd = new CrawlerCommentCommand
                    {
                        PostIds = postIds,
                        Platform = Platform.Tiktok,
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
                    await _kafkaProducerService.PublishRadomAsync(_kafka.SentimentPostTriggerTiktok, jsonSentimentPost);
                }
                else
                {
                    Console.WriteLine($"[Skip] No new comments for post , skipping sentiment trigger.");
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Handler] Unexpected error in GetUserVideoHandler");
                return new ResponseViewModel
                {
                    StatusCode = "400",
                };
            }
        }
    }
}
