using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Command.Gemini;
using SLMS.Crawler.Command.GeminiPrompt;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.Constant.CrawTiktok;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawl.ViewModel;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using SLMS.Crawler.Helper.CrawlingStatus;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using SLMS.Crawler.ViewModel.CrawlerTiktok.CommentTiktok;
using Microsoft.EntityFrameworkCore;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.RequestTiktok;
using SLMS.Crawler.Helper.Notification;
using System.Net;
using SLMS.Crawler.Helper.Encryption;
namespace SLMS.Crawler.Handler.CrawlerTiktok
{
    public class GetCommentPostTiktokHandler : CrawlerTiktokBaseHandler, IRequestHandler<GetCommentTiktokCommand, ResponseViewModel>
    {
        private readonly ILogger<GetCommentPostTiktokHandler> _logger;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly IServiceProvider _serviceProvider;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly CalculateRequestTiktok _calculateRequestTiktok;
        private readonly SendNotification _sendNotification;

        public GetCommentPostTiktokHandler(
            IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IOptions<TiktokApiSettings> tiktokApiSettings,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IConnectionMultiplexer redis,
            ILogger<GetCommentPostTiktokHandler> logger
            , IEventBusProducerService kafkaProducerService,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IServiceProvider serviceProvider,
            CrawlingStatusHelper crawlingStatusHelper,
            CalculateRequestTiktok calculateRequestTiktok,
            SendNotification sendNotification
            ) : base(unitOfWork, httpClient, apiKeyApiSettings, tiktokApiSettings, geminiApiSettings, redis, crawlingStatusHelper, sendNotification, logger)
        {
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _serviceProvider = serviceProvider;
            _crawlingStatusHelper = crawlingStatusHelper;
            _calculateRequestTiktok = calculateRequestTiktok;
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(GetCommentTiktokCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, request.PostIds.Count());
                var topicEntity = await _unitOfWork.Topic.GetById(request.TopicId);
                var allCommentToDecreaeMoney = new List<SLMS.Entity.EntityModel.Comments>();
                if (topicEntity == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                    };
                }
                var tiktokApiKey = await GetAvailableTiktokApiKeyAsync();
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
                    var tiktokUpdate = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x=>x.Note.Equals("Tiktok scraper"));
                    if (tiktokUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        tiktokUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(tiktokUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    //await _sendNotification.SendNotificationToUser(notification);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, request.PostIds.Count());
                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Không tìm thấy api key hoặc api đã hết hạn. Vui lòng kiểm tra lại api"
                    };
                }
                var tiktokApiKeyDecrypt = EncryptionHelper.Decrypt(tiktokApiKey.ApiKey, Key, IV);
                foreach (var posId in request.PostIds)
                {
                    var result = new Dictionary<Guid, PromptComment>();
                    try
                    {
                        if (tiktokApiKey.Status == ApikeyStatus.Exceeded)
                        {
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                            continue;
                        }
                        var Post = await _unitOfWork.Post.GetById(posId);
                        if (Post == null) continue;
                        var awemeId = ExtractAwemeId(Post.OriginUrl);
                        if (string.IsNullOrEmpty(awemeId))
                        {
                            continue;
                        }
                        string commentCount = (!string.IsNullOrEmpty(request.MaxCommentPerPost) && int.TryParse(request.MaxCommentPerPost, out _))
                          ? request.MaxCommentPerPost
                          : Post.CommentCount.ToString();

                        var apiUrl = $"https://tiktok-api23.p.rapidapi.com/api/post/comments?videoId={awemeId}&count={commentCount}";
                        //var apiUrl = $"https://tiktok-api23.p.rapidapi.com/api/post/comments?videoId={awemeId}&count={request.MaxCommentPerPost}";
                        //var apiUrl = $"https://tiktok-data-api2.p.rapidapi.com/comment/comments?aweme_id={awemeId}&count={Post.CommentCount}";
                        long? Cursor = null;
                        bool hasMore = true;
                        var allComments = new List<SLMS.Entity.EntityModel.Comments>();
                        while (hasMore)
                        {
                            if (tiktokApiKey.Status == ApikeyStatus.Exceeded)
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
                                if (Cursor.HasValue)
                                {
                                    pagedUrl += $"&cursor={Cursor.Value}";
                                }
                                var httpRequest = new HttpRequestMessage(HttpMethod.Get, pagedUrl);
                                httpRequest.Headers.Add("x-rapidapi-host", HostForSearch);
                                httpRequest.Headers.Add("x-rapidapi-key", tiktokApiKeyDecrypt);

                                var response = await _httpClient.SendAsync(httpRequest);
                                var content = await response.Content.ReadAsStringAsync();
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
                                        //    Data = tiktokApiKey,
                                        //};
                                        var tiktokUpdate = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Tiktok scraper"));
                                        if (tiktokUpdate.Status != ApikeyStatus.Exceeded)
                                        {
                                            tiktokUpdate.Status = ApikeyStatus.Exceeded;
                                            _unitOfWork.ApiKey.Update(tiktokUpdate);
                                            await _unitOfWork.CommitAsync();
                                        }
                                        //await _sendNotification.SendNotificationToUser(notification);
                                    }
                                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                                    break;
                                }
                                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<TikTokCommentResponse>(content, options);
                                var commentList = apiResponse?.Comments;
                                foreach (var c in commentList)
                                {
                                    if (int.TryParse(commentCount, out int maxComments) && allComments.Count >= maxComments)
                                    {
                                        hasMore = false; // Dừng vòng while cha
                                        break;
                                    }
                                    var comment = new SLMS.Entity.EntityModel.Comments
                                    {
                                        Id = Guid.NewGuid(),
                                        PostId = posId,
                                        OriginCommentId = c.CommentId,
                                        Content = c.Text,
                                        CommentUserName = c.User.Nickname,
                                        ReactionCount = c.ReactionCount,
                                        ReplyCount = c.ReplyCount,
                                        CommentSentimentType = Sentiment.Neutral,
                                        CommentDate = DateTimeOffset.FromUnixTimeSeconds(c.CreateTime).DateTime,
                                        CreatedDate = DateTime.UtcNow,
                                        UpdatedDate = DateTime.UtcNow,
                                        IsActive = true,
                                        AuthorImageUrl = c.User.AvatarThumb.UrlList.FirstOrDefault(),
                                        CreatedBy = topicEntity.UserId
                                    };
                                    if (allComments.Any(x => x.OriginCommentId == comment.OriginCommentId && x.PostId == posId))
                                    {
                                        continue;
                                    }
                                    var commentExist = _unitOfWork.Comment.GetQueryable().FirstOrDefault(x => x.PostId == posId && x.OriginCommentId == c.CommentId);
                                    if (commentExist != null)
                                    {
                                        comment.Id = commentExist.Id;
                                    }
                                    allComments.Add(comment);
                                    if (c.ReplyCount > 0)
                                    {

                                        var apiGetReplyUrl = $"https://tiktok-api23.p.rapidapi.com/api/post/comment/replies?videoId={awemeId}&commentId={c.CommentId}&count=6";

                                        long? CursorGetReply = null;
                                        bool hasMoreGetReply = true;

                                        while (hasMoreGetReply)
                                        {
                                            if (tiktokApiKey.Status == ApikeyStatus.Exceeded)
                                            {
                                                hasMoreGetReply = false; // dừng vòng reply
                                                hasMore = false; // dừng vòng comment
                                                break;
                                            }
                                            try
                                            {
                                                var pageApiGetReplyUrl = apiGetReplyUrl;
                                                if (CursorGetReply.HasValue)
                                                {
                                                    pageApiGetReplyUrl += $"&cursor={CursorGetReply.Value}";
                                                }
                                                var httpGetReplyRequest = new HttpRequestMessage(HttpMethod.Get, pageApiGetReplyUrl);
                                                httpGetReplyRequest.Headers.Add("x-rapidapi-host", HostForSearch);
                                                httpGetReplyRequest.Headers.Add("x-rapidapi-key", tiktokApiKeyDecrypt);
                                                var responseGetReply = await _httpClient.SendAsync(httpGetReplyRequest);
                                                var contentGetReply = await responseGetReply.Content.ReadAsStringAsync();
                                                await _calculateRequestTiktok.IncreaseTopicRequest(request.TopicId, 1);
                                                if (!responseGetReply.IsSuccessStatusCode)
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
                                                        //    Data = tiktokApiKey,
                                                        //};
                                                        var tiktokUpdate = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Tiktok scraper"));
                                                        if (tiktokUpdate.Status != ApikeyStatus.Exceeded)
                                                        {
                                                            tiktokUpdate.Status = ApikeyStatus.Exceeded;
                                                            _unitOfWork.ApiKey.Update(tiktokUpdate);
                                                            await _unitOfWork.CommitAsync();
                                                        }
                                                        //await _sendNotification.SendNotificationToUser(notification);
                                                    }
                                                    break;
                                                }
                                                var replyResponse = System.Text.Json.JsonSerializer.Deserialize<TikTokCommentResponse>(contentGetReply, options);
                                                var replyList = replyResponse?.Comments;
                                                if (replyList != null)
                                                {
                                                    foreach (var cpl in replyList)
                                                    {
                                                        if (int.TryParse(commentCount, out int maxCommentTochecks) && allComments.Count >= maxCommentTochecks)
                                                        {
                                                            hasMoreGetReply = false; // dừng vòng reply
                                                            hasMore = false; // dừng vòng comment
                                                            break;
                                                        }
                                                        var commentReply = new SLMS.Entity.EntityModel.Comments
                                                        {
                                                            Id = Guid.NewGuid(),
                                                            PostId = posId,
                                                            OriginCommentId = cpl.CommentId,
                                                            Content = cpl.Text,
                                                            CommentUserName = cpl.User.Nickname,
                                                            ReactionCount = cpl.ReactionCount,
                                                            ReplyCount = cpl.ReplyCount,
                                                            CommentSentimentType = Sentiment.Neutral,
                                                            CommentDate = DateTimeOffset.FromUnixTimeSeconds(cpl.CreateTime).DateTime,
                                                            CreatedDate = DateTime.UtcNow,
                                                            UpdatedDate = DateTime.UtcNow,
                                                            IsActive = true,
                                                            AuthorImageUrl = cpl.User?.AvatarThumb?.UrlList?.FirstOrDefault(),
                                                            ParentCommentId = comment.Id,
                                                            OriginParentCommentId = comment.OriginCommentId,
                                                            CreatedBy = topicEntity.UserId
                                                        };
                                                        if (allComments.Any(x => x.OriginCommentId == commentReply.OriginCommentId && x.PostId == posId))
                                                        {
                                                            continue;
                                                        }
                                                        allComments.Add(commentReply);
                                                    }
                                                }
                                                CursorGetReply = replyResponse?.Cursor;
                                                hasMoreGetReply = replyResponse?.HasMore == 1;
                                            }
                                            catch (Exception ex)
                                            {
                                                _logger?.LogError(ex, "Error during paginated reply crawling for comment {CommentId}", c.CommentId);
                                                break;
                                            }
                                        }
                                    }

                                }
                                Cursor = apiResponse?.Cursor;
                                hasMore = apiResponse?.HasMore == 1;
                            }
                            catch (Exception ex)
                            {
                                _logger?.LogError(ex, "Error during paginated comment crawling for post {PostId}", posId);
                                //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                                continue;
                            }
                        }
                        if (allComments.Any())
                        {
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
                            await _unitOfWork.CommitAsync();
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
                            await _kafkaProducerService.PublishRadomAsync(_kafka.SentimentCommentTriggerTiktok, json);
                        }
                        else
                        {
                            Console.WriteLine($"[GetCommentTiktok] No new comments for post, skipping sentiment trigger.");
                            await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                        }

                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "Unhandled error in GetCommentByPostIdAsync for post {PostId}", posId);
                        //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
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
                    Data = new List<CommentTiktokViewModel>()
                };

            }
        }
    }
}
