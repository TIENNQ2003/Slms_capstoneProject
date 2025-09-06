using MediatR;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using Microsoft.Extensions.Options;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Command.GeminiPrompt;
using Newtonsoft.Json.Linq;
using SLMS.Entity.EntityModel;
using Newtonsoft.Json;
using SLMS.Crawler.Command.Gemini;
using StackExchange.Redis;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Helper.CrawlingStatus;
using Microsoft.EntityFrameworkCore;
using System.Net;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.Helper.Encryption;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Helper.Notification;
using Org.BouncyCastle.Asn1.Ocsp;
using SLMS.Crawler.Command.PostPromptCommand;

namespace SLMS.Crawler.Handler.CrawlerYoutube
{
    public class GetCommentYoutubeHandler : CrawlerYoutubeBaseHandler, IRequestHandler<GetCommentYoutubeCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        private readonly KafkaSettingsViewModel _kafka;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly ILogger<GetCommentYoutubeHandler> _logger;
        private readonly CalculateRequestYoutube _calculateRequestYoutube;
        private readonly SendNotification _sendNotification;

        public GetCommentYoutubeHandler(IUnitOfWork unitOfWork,
             IHttpContextAccessor httpContext,
             HttpClient httpClient,
             IOptions<YoutubeApiSettings> youtubeApiSettings,
             IOptions<ApiKeyApiSettings> apiKeyApiSettings,
             IOptions<GeminiApiSettings> geminiApiSettings,
             IEventBusProducerService kafkaProducerService,
             IOptions<KafkaSettingsViewModel> kafkaOptions,
             IServiceProvider serviceProvider,
             IConnectionMultiplexer redis,
             ILogger<GetCommentYoutubeHandler> logger,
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

        public async Task<ResponseViewModel> Handle(GetCommentYoutubeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, request.PostIds.Count());
                var topicEntity =  _unitOfWork.Topic.GetQueryable().FirstOrDefault(x=>x.Id == request.TopicId);
                
                var youtubeApiKey = await GetAvailableYoutubeApiKeyAsync();
                if (youtubeApiKey == null || string.IsNullOrEmpty(youtubeApiKey.ApiKey))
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
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, request.PostIds.Count());
                    //await _sendNotification.SendNotificationToUser(notification);
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Youtube API đã hết hạn, tiếp tục các platform khác."
                    };
                }

                var youtubeApiKeyDecrypt = EncryptionHelper.Decrypt(youtubeApiKey.ApiKey, Key, IV);

                foreach (var posId in request.PostIds)
                {
                    var result = new Dictionary<Guid, PromptComment>();
                    try
                    {
                        if (youtubeApiKey.Status == ApikeyStatus.Exceeded)
                        {
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                            continue;
                        }

                        var Post = await _unitOfWork.Post.GetById(posId);
                        if (Post == null) continue;

                        var videoId = Post.OriginPostId;
                        if (string.IsNullOrEmpty(videoId))
                        {
                            continue;
                        }

                        string commentCount = (!string.IsNullOrEmpty(request.MaxCommentPerPost) && int.TryParse(request.MaxCommentPerPost, out _))
                          ? request.MaxCommentPerPost
                          : Post.CommentCount.ToString();

                        var apiUrl = $"{YoutubeBaseUrl}/commentThreads?part=snippet&videoId={videoId}&maxResults=100&order=time&key={youtubeApiKeyDecrypt}";
                        string? nextPageToken = null;
                        bool hasMore = true;
                        var allComments = new List<SLMS.Entity.EntityModel.Comments>();

                        while (hasMore)
                        {
                            if (youtubeApiKey.Status == ApikeyStatus.Exceeded)
                            {
                                hasMore = false;
                                break;
                            }
                            if (int.TryParse(commentCount, out int maxCommentPerposts) && allComments.Count >= maxCommentPerposts)
                            {
                                hasMore = false;
                                break;
                            }

                            try
                            {
                                var pagedUrl = apiUrl;
                                if (!string.IsNullOrEmpty(nextPageToken))
                                {
                                    pagedUrl += $"&pageToken={nextPageToken}";
                                }

                                var response = await _httpClient.GetAsync(pagedUrl, cancellationToken);
                                await _calculateRequestYoutube.IncreaseTopicRequest(request.TopicId, 1);

                                if (!response.IsSuccessStatusCode)
                                {
                                    if (response.StatusCode == HttpStatusCode.Forbidden)
                                    {
                                        var errorContent = await response.Content.ReadAsStringAsync();
                                        if (errorContent.Contains("commentsDisabled"))
                                        {
                                            _logger.LogInformation("[YouTube] Comments disabled for video {VideoId}. Skipping.", videoId);
                                            break;
                                        }
                                    }
                                    else if (response.StatusCode == HttpStatusCode.TooManyRequests)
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
                                }

                                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                                if (string.IsNullOrWhiteSpace(content))
                                {
                                    _logger.LogWarning("[YouTube API] Empty response for videoId={videoId}. Skipping this iteration.", videoId);
                                    break;
                                }

                                var json = JObject.Parse(content);
                                var items = json["items"];
                                if (items == null || !items.Any()) break;

                                foreach (var item in items)
                                {
                                    if (int.TryParse(commentCount, out int maxComments) && allComments.Count >= maxComments)
                                    {
                                        hasMore = false;
                                        break;
                                    }

                                    var threadSnippet = item["snippet"];
                                    var topLevelComment = threadSnippet?["topLevelComment"];
                                    var topSnippet = topLevelComment?["snippet"];
                                    var topLevelCommentId = topLevelComment?["id"]?.ToString();

                                    var comment = new SLMS.Entity.EntityModel.Comments
                                    {
                                        Id = Guid.NewGuid(),
                                        PostId = posId,
                                        OriginCommentId = topLevelCommentId,
                                        Content = topSnippet?["textDisplay"]?.ToString(),
                                        CommentUserName = topSnippet?["authorDisplayName"]?.ToString(),
                                        ReactionCount = int.Parse(topSnippet?["likeCount"]?.ToString() ?? "0"),
                                        ReplyCount = int.Parse(threadSnippet?["totalReplyCount"]?.ToString() ?? "0"),
                                        CommentSentimentType = Sentiment.Neutral,
                                        CommentDate = DateTime.Parse(topSnippet?["publishedAt"]?.ToString() ?? DateTime.UtcNow.ToString()),
                                        CreatedDate = DateTime.UtcNow,
                                        UpdatedDate = DateTime.UtcNow,
                                        IsActive = true,
                                        AuthorImageUrl = topSnippet?["authorProfileImageUrl"]?.ToString()
                                    };

                                    if (allComments.Any(x => x.OriginCommentId == comment.OriginCommentId && x.PostId == posId))
                                    {
                                        continue;
                                    }
                                    var commentExist = _unitOfWork.Comment.GetQueryable().FirstOrDefault(x => x.PostId == posId && x.OriginCommentId == topLevelCommentId);
                                    if (commentExist != null)
                                    {
                                        comment.Id = commentExist.Id;
                                    }
                                    allComments.Add(comment);

                                    if (comment.ReplyCount > 0)
                                    {
                                        var apiGetReplyUrl = $"{YoutubeBaseUrl}/comments?part=snippet&maxResults=100&parentId={topLevelCommentId}&key={youtubeApiKeyDecrypt}";
                                        string? replyPageToken = null;
                                        bool hasMoreGetReply = true;

                                        while (hasMoreGetReply)
                                        {
                                            if (youtubeApiKey.Status == ApikeyStatus.Exceeded)
                                            {
                                                hasMoreGetReply = false;
                                                hasMore = false;
                                                break;
                                            }

                                            try
                                            {
                                                var pageApiGetReplyUrl = apiGetReplyUrl;
                                                if (!string.IsNullOrEmpty(replyPageToken))
                                                {
                                                    pageApiGetReplyUrl += $"&pageToken={replyPageToken}";
                                                }

                                                var responseGetReply = await _httpClient.GetAsync(pageApiGetReplyUrl, cancellationToken);
                                                await _calculateRequestYoutube.IncreaseTopicRequest(request.TopicId, 1);

                                                if (!responseGetReply.IsSuccessStatusCode)
                                                {
                                                    if (responseGetReply.StatusCode == HttpStatusCode.Forbidden || responseGetReply.StatusCode == HttpStatusCode.TooManyRequests)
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
                                                    break;
                                                }

                                                var contentGetReply = await responseGetReply.Content.ReadAsStringAsync(cancellationToken);
                                                var replyJson = JObject.Parse(contentGetReply);
                                                var replyItems = replyJson["items"];
                                                if (replyItems != null)
                                                {
                                                    foreach (var replyItem in replyItems)
                                                    {
                                                        if (int.TryParse(commentCount, out int maxCommentTochecks) && allComments.Count >= maxCommentTochecks)
                                                        {
                                                            hasMoreGetReply = false;
                                                            hasMore = false;
                                                            break;
                                                        }

                                                        var replySnippet = replyItem["snippet"];
                                                        var replyId = replyItem["id"]?.ToString();

                                                        var commentReply = new SLMS.Entity.EntityModel.Comments
                                                        {
                                                            Id = Guid.NewGuid(),
                                                            PostId = posId,
                                                            OriginCommentId = replyId,
                                                            Content = replySnippet?["textDisplay"]?.ToString(),
                                                            CommentUserName = replySnippet?["authorDisplayName"]?.ToString(),
                                                            ReactionCount = int.Parse(replySnippet?["likeCount"]?.ToString() ?? "0"),
                                                            ReplyCount = 0,
                                                            CommentSentimentType = Sentiment.Neutral,
                                                            CommentDate = DateTime.Parse(replySnippet?["publishedAt"]?.ToString() ?? DateTime.UtcNow.ToString()),
                                                            CreatedDate = DateTime.UtcNow,
                                                            UpdatedDate = DateTime.UtcNow,
                                                            IsActive = true,
                                                            AuthorImageUrl = replySnippet?["authorProfileImageUrl"]?.ToString(),
                                                            ParentCommentId = comment.Id,
                                                            OriginParentCommentId = comment.OriginCommentId,
                                                        };

                                                        if (allComments.Any(x => x.OriginCommentId == commentReply.OriginCommentId && x.PostId == posId))
                                                        {
                                                            continue;
                                                        }
                                                        allComments.Add(commentReply);
                                                    }
                                                }
                                                replyPageToken = replyJson["nextPageToken"]?.ToString();
                                                hasMoreGetReply = !string.IsNullOrEmpty(replyPageToken);
                                            }
                                            catch (Exception ex)
                                            {
                                                _logger?.LogError(ex, "Error during paginated reply crawling for comment {CommentId}", topLevelCommentId);
                                                break;
                                            }
                                        }
                                    }
                                }
                                nextPageToken = json["nextPageToken"]?.ToString();
                                hasMore = !string.IsNullOrEmpty(nextPageToken);
                            }
                            catch (Exception ex)
                            {
                                _logger?.LogError(ex, "Error during paginated comment crawling for post {PostId}", posId);
                                continue;
                            }
                        }

                        if (allComments.Any())
                        {
                            // Map các comment từ OriginCommentId để xử lý ParentCommentId sau
                            var commentMap = new Dictionary<string, Comments>();
                            foreach (var c in allComments)
                            {
                                if (string.IsNullOrEmpty(c.OriginCommentId)) continue;
                                if (!commentMap.ContainsKey(c.OriginCommentId))
                                {
                                    commentMap[c.OriginCommentId] = c;
                                }
                                else
                                {
                                    _logger?.LogWarning("Duplicate OriginCommentId found: {OriginCommentId}, skipping", c.OriginCommentId);
                                }
                            }

                            // Truy xuất các comment đã tồn tại trong DB
                            var originIds = commentMap.Keys.ToList();
                            var existingComments = new Dictionary<string, Comments>();
                            foreach (var comment in _unitOfWork.Comment.FindAll(c => c.PostId == posId && originIds.Contains(c.OriginCommentId)))
                            {
                                if (string.IsNullOrEmpty(comment.OriginCommentId)) continue;

                                if (!existingComments.ContainsKey(comment.OriginCommentId))
                                {
                                    existingComments[comment.OriginCommentId] = comment;
                                }
                                else
                                {
                                    _logger?.LogWarning("Duplicate comment in DB found with OriginCommentId = {OriginCommentId} for post = {PostId}", comment.OriginCommentId, posId);
                                }
                            }

                            var toInsert = new List<Comments>();
                            var toUpdate = new List<Comments>();

                            // Gộp kết quả để gửi vào sentiment command
                            foreach (var c in allComments)
                            {
                                if (existingComments.TryGetValue(c.OriginCommentId, out var existing))
                                {
                                    existing.Content = c.Content;
                                    existing.CommentUserName = c.CommentUserName;
                                    existing.ReactionCount = c.ReactionCount;
                                    existing.ReplyCount = c.ReplyCount;
                                    existing.CommentDate = c.CommentDate;
                                    existing.UpdatedDate = DateTime.UtcNow;
                                    existing.AuthorImageUrl = c.AuthorImageUrl;
                                    existing.OriginParentCommentId = c.OriginParentCommentId;

                                    toUpdate.Add(existing);

                                    result[existing.Id] = new PromptComment
                                    {
                                        Id = existing.Id,
                                        Content = existing.Content ?? "",
                                        ReactionCount = existing.ReactionCount
                                    };
                                }
                                else
                                {
                                    toInsert.Add(c);

                                    result[c.Id] = new PromptComment
                                    {
                                        Id = c.Id,
                                        Content = c.Content ?? "",
                                        ReactionCount = c.ReactionCount
                                    };
                                }
                            }

                            if (toInsert.Any()) _unitOfWork.Comment.Insert(toInsert);
                            if (toUpdate.Any()) _unitOfWork.Comment.Update(toUpdate);

                            // Lưu toàn bộ comment trước
                            await _unitOfWork.CommitAsync();

                            // Cập nhật lại ParentCommentId cho các reply sau khi DB đã có đầy đủ comment.Id
                            var commentDbMap = _unitOfWork.Comment
                                .FindAll(c => c.PostId == posId && originIds.Contains(c.OriginCommentId))
                                .ToDictionary(c => c.OriginCommentId);

                            var updated = new List<Comments>();

                            foreach (var c in commentDbMap.Values.Where(x => !string.IsNullOrEmpty(x.OriginParentCommentId)))
                            {
                                if (commentDbMap.TryGetValue(c.OriginParentCommentId!, out var parent))
                                {
                                    c.ParentCommentId = parent.Id;
                                    c.UpdatedDate = DateTime.UtcNow;
                                    updated.Add(c);
                                }
                            }

                            if (updated.Any())
                            {
                                _unitOfWork.Comment.Update(updated);
                                await _unitOfWork.CommitAsync();
                            }

                            // Push vào Kafka
                            var cmd = new GetSentimentCommentCommand
                            {
                                PostId = posId,
                                Content = Post.Content,
                                ViewCount = Post.ViewCount,
                                LikeCount = Post.ReactionCount,
                                CommentCount = Post.CommentCount,
                                CommentMap = result,
                                TopicId = request.TopicId,
                            };

                            string json = JsonConvert.SerializeObject(cmd);
                            await _kafkaProducerService.PublishRadomAsync(_kafka.SentimentCommentTriggerYoutube, json);
                        }
                        else
                        {
                            Console.WriteLine($"[GetCommentYoutube] No new comments for post, skipping sentiment trigger.");
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                        }

                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "Unhandled error in GetCommentYoutubeHandler for post {PostId}", posId);
                        continue;
                    }
                }

                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                return new ResponseViewModel
                {
                    StatusCode = "200",
                };
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unhandled error");
                return new ResponseViewModel
                {
                    StatusCode = "500",
                   Message="Có lỗi đã xảy ra khi thu thập bình luận.",
                   Data = ex.Message
                };
            }
        }
    }
}