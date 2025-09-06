using MediatR;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Video.VideoTiktokKeyword;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Command.Gemini;
using SLMS.Crawler.Command.PostPromptCommand;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System.Text.Json;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Command.Kafka;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.RequestTiktok;
using SLMS.Crawler.Helper.Notification;
using System.Net;
using SLMS.Crawler.Helper.Encryption;
using Microsoft.EntityFrameworkCore;
namespace SLMS.Crawler.Handler.CrawlerTiktok
{
    public class GetVideoByKeywordHandler : CrawlerTiktokBaseHandler, IRequestHandler<GetVieoBykeywordCommand, ResponseViewModel>
    {
        private readonly ILogger<GetVideoByKeywordHandler> _logger;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly CalculateRequestTiktok _calculateRequestTiktok;
        private readonly SendNotification _sendNotification;
        public GetVideoByKeywordHandler(IUnitOfWork unitOfWork, HttpClient httpClient, IOptions<ApiKeyApiSettings> apiKeyApiSettings, IOptions<TiktokApiSettings> tiktokApiSettings, IOptions<GeminiApiSettings> geminiApiSettings, IConnectionMultiplexer redis, ILogger<GetVideoByKeywordHandler> logger,
             IEventBusProducerService kafkaProducerService, IOptions<KafkaSettingsViewModel> kafkaOptions,
             CrawlingStatusHelper crawlingStatusHelper,
             CalculateRequestTiktok calculateRequestTiktok,
             SendNotification sendNotification
            ) : base(unitOfWork, httpClient, apiKeyApiSettings, tiktokApiSettings, geminiApiSettings, redis, crawlingStatusHelper, sendNotification, logger)
        {
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _crawlingStatusHelper = crawlingStatusHelper;
            _calculateRequestTiktok = calculateRequestTiktok;
            _sendNotification = sendNotification;
        }
        public async Task<ResponseViewModel> Handle(GetVieoBykeywordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (await ShouldStopCrawlingAsync(request.TopicId))
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    return new ResponseViewModel { StatusCode = "200", Message = "Topic đã được dừng" };
                }
                var allPosts = new List<SLMS.Entity.EntityModel.Posts>();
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
                        Message = "Gemini API đã hết hạn. Dừng toàn bộ quá trình thu ."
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
                var postListToCheckSentiment = new List<PostPromptCommand>();
                var topicKeywordList = _unitOfWork.TopicKeyWord.FindAll(x => x.TopicId == request.TopicId && x.IsActive == true).ToList();
                var dateThreshold = request.PublishDateAfter;
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                int maxPosts = request.MaxPostPerCrawlTopic != null
                                ? int.Parse(request.MaxPostPerCrawlTopic)
                                : 30;
                foreach (var keywordEntry in topicKeywordList)
                {
                    try
                    {
                        var keyword = keywordEntry.Keywords?.Trim();
                        if (string.IsNullOrWhiteSpace(keyword)) continue;

                        var encodedKeyword = Uri.EscapeDataString(keyword);
                        long cursor = 0;
                        bool hasMore = true;
                        bool dateValid = true;
                        var postsToAdd = new List<SLMS.Entity.EntityModel.Posts>();
                        while (hasMore && dateValid)
                        {
                            var apiUrl = $"https://tiktok-api23.p.rapidapi.com/api/search/video?keyword={encodedKeyword}&cursor={cursor}";

                            var httpRequest = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                            httpRequest.Headers.Add("x-rapidapi-host", HostForSearch);
                            httpRequest.Headers.Add("x-rapidapi-key", tiktokApiKeyDecrypt);

                            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                            await _calculateRequestTiktok.IncreaseTopicRequest(request.TopicId, 1);
                            if (!response.IsSuccessStatusCode)
                            {
                                if (response.StatusCode == HttpStatusCode.TooManyRequests) // hoặc (int)response.StatusCode == 429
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
                            var content = await response.Content.ReadAsStringAsync(cancellationToken);
                            if (string.IsNullOrWhiteSpace(content))
                            {
                                _logger.LogWarning("[TikTok API] Empty response for secUid={secObjectId}. Skipping this iteration.");
                                break; // hoặc continue, tùy logic bạn mong muốn
                            }
                            var apiResponse = System.Text.Json.JsonSerializer.Deserialize<TikTokSearchData>(content, options);
                            var rawItems = apiResponse?.ItemList;
                            if (rawItems == null || !rawItems.Any()) break;

                            var items = rawItems.OrderByDescending(x => x.CreateTime);
                            foreach (var item in items)
                            {
                                var publishDate = DateTimeOffset.FromUnixTimeSeconds(item.CreateTime).DateTime;
                                
                                if (postsToAdd.Count() > maxPosts)
                                {
                                    dateValid = false;
                                    break;
                                }
                                if (publishDate <= dateThreshold)
                                {
                                    continue;
                                }
                                var post = new SLMS.Entity.EntityModel.Posts
                                {
                                    Id = Guid.NewGuid(),
                                    OriginPostId = item.Id,
                                    Title = item.Desc,
                                    OriginUrl = $"https://www.tiktok.com/@{item.Author?.UniqueId}/video/{item.Id}",
                                    ReactionCount = int.TryParse(item.Stats?.DiggCount, out var result) ? result : 0,
                                    PublishDate = publishDate,
                                    TopicId = request.TopicId,
                                    Content = "",
                                    SummaryContent = "",
                                    ReactionDetail = "",
                                    SentimentType = Sentiment.Neutral,
                                    MediaEffectType = MediaEffect.Neutral,
                                    ReshareCount = int.TryParse(item.Stats?.ShareCount, out var shareCount) ? shareCount : 0,
                                    CommentCount = int.TryParse(item.Stats?.CommentCount, out var commentCount) ? commentCount : 0,
                                    ViewCount = int.TryParse(item.Stats?.PlayCount, out var playCount) ? playCount : 0,
                                    //MediaEffectSummary = "",
                                    PostPlatform = Platform.Tiktok,
                                    IsActive = true,
                                    AuthorImageUrl = item.Author.AvatarThumb,
                                    CreatedBy = topicEntity.UserId
                                };

                                if (!allPosts.Any(p => p.OriginPostId == post.OriginPostId))
                                {
                                    allPosts.Add(post);
                                    postsToAdd.Add(post);

                                }
                            }
                            hasMore = apiResponse?.HasMore == 1;
                            cursor = apiResponse?.Cursor ?? 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[KeywordProcessing] Error while processing keyword: {Keyword}", keywordEntry.Keywords);
                        continue; // tiếp tục post tiếp theo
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
                            Content = post.Content,
                            SummaryContent = post.SummaryContent,
                            ReactionDetail = post.ReactionDetail,
                            SentimentType = post.SentimentType,
                            MediaEffectType = post.MediaEffectType,
                            ReshareCount = post.ReshareCount,
                            CommentCount = post.CommentCount,
                            ViewCount = post.ViewCount,
                            PostPlatform = post.PostPlatform,
                            AuthorImageUrl = post.AuthorImageUrl,
                            CreatedBy=post.CreatedBy
                        };
                        postsToInsert.Add(cmd);
                        postIds.Add(post.Id);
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
                var redisKey = $"run_topic_{request.TopicId}";
                var redisValue = await _redis.StringGetAsync(redisKey);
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
                _logger.LogError(ex, "[GetVideoByKeywordHandler] Lỗi không xác định.");
                return new ResponseViewModel
                {
                    StatusCode = "429",
                };
            }
        }
    }
}
