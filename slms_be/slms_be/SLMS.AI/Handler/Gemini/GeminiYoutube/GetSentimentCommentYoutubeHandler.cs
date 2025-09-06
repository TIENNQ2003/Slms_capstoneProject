using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.GeminiPrompt;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.Domain.ViewModel;
using SLMS.AI.ViewModel.Kafka;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Training.Data.Infrastructure.Interfaces;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Helper.Constant.CalculateMediaEffect;
using SLMS.AI.Helper.Constant.CalculateMediaCrisis;
using SLMS.AI.Helper.ApiKey;
using Microsoft.EntityFrameworkCore;
using SLMS.AI.Helper.Notification;
using Training.Data.Infrastructure.Implementation;
using SLMS.AI.Helper.TokenGemini;

namespace SLMS.AI.Handler.Gemini.GeminiYoutube
{
    public class GetSentimentCommentYoutubeHandler : GetSentimentYoutubeBaseHandler, IRequestHandler<GetSentimentCommentYoutubeCommand, ResponseViewModel>
    {
        private readonly ILogger<GetSentimentCommentYoutubeHandler> _logger;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly SendNotification _sendNotification;

        public GetSentimentCommentYoutubeHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            ILogger<GetSentimentCommentYoutubeHandler> logger,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            IConnectionMultiplexer redis
            ) :
            base(unitOfWork,
                geminiApiSettings,
                apiKeyApiSettings,
                httpClient, sendNotification, tokenGeminiHelper, redis, logger)
        {
            _logger = logger;
            _sendNotification = sendNotification;
        }

        // Cách 1: Sử dụng flag để kiểm soát thông báo
        public async Task<ResponseViewModel> Handle(GetSentimentCommentYoutubeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var topicEntity =  _unitOfWork.Topic.GetQueryable().FirstOrDefault(x=>x.Id == request.TopicId);
                var post = _unitOfWork.Post.GetQueryable().Include(x => x.Topic).FirstOrDefault(x => x.Id == request.PostId);
                var allComments = request.CommentMap.Values.ToList();

                if (!allComments.Any()) return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Không tìm thấy bình luận để phân tích."
                };

                var geminiResult = new SentimentCommentPromptViewModel
                {
                    CommentSentiment = new List<CommentSentiment>(),
                    CommunicationEffectiveness = null
                };

                var batchedComments = allComments
                    .Select((c, i) => new { c, i })
                    .GroupBy(x => x.i / 10)
                    .Select(g => g.Select(x => x.c).ToList());

                bool apiExceeded = false;
                foreach (var batch in batchedComments)
                {
                    var (batchResult, isExceeded) = await GetSentimentComment(new SentimentCommentPromptCommand
                    {
                        Content = post.Title,
                        CommentCount = post.CommentCount,
                        LikeCount = post.ReactionCount,
                        ViewCount = post.ViewCount,
                        Comments = batch
                    }, topicEntity.Id, topicEntity.UserId);

                    if (isExceeded)
                    {
                        apiExceeded = true;
                        break; // Thoát vòng lặp ngay khi gặp lỗi
                    }

                    if (batchResult?.CommentSentiment != null)
                        geminiResult.CommentSentiment.AddRange(batchResult.CommentSentiment);

                    await Task.Delay(500);
                }

                if (apiExceeded)
                {
                    var existGemini = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Gemini"));
                    if (existGemini?.Status != ApikeyStatus.Exceeded)
                    {
                        existGemini.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(existGemini);
                        await _unitOfWork.CommitAsync();

                        //var notification = new ViewModel.Notifications.NotificationKafka
                        //{
                        //    Title = $"Chuyên đề {topicEntity.Name}: Có lỗi xảy ra khi phân tích sắc thái bình luận.",
                        //    Message = $"Gemini api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                        //    MessageCode = "Notification",
                        //    SentDate = DateTime.Now,
                        //    NotificationType = NotificationTypeEnum.Alert,
                        //    Link = "",
                        //    UserIds = new List<Guid> { topicEntity.UserId },
                        //    Data = null,
                        //};
                        //await _sendNotification.SendNotificationToUser(notification);
                    }

                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Gemini API đã hết hạn.",
                        Data = null
                    };
                }
                var sentimentList = ExtractSentimentDistribution(geminiResult.CommentSentiment);

                var mediaEffectScore = CalculateMediaEffect.GetMediaEffect(
                   Platform.Youtube,
                   sentimentList,
                   post.ViewCount,
                   post.ReactionCount,
                   post.CommentCount);

                var mediaCrisisScore = CalculateMediaCrisis.GetMediaCrisis(
                    Platform.Youtube,
                    sentimentList,
                    post.ViewCount,
                    post.ReactionCount,
                    post.CommentCount,
                    post.ReshareCount,
                    null,
                    mediaEffectScore);
                var commentEntities = _unitOfWork.Comment.FindAll(x => x.PostId == post.Id).ToList();

                if (geminiResult != null)
                {
                    if (geminiResult.CommentSentiment != null)
                    {
                        foreach (var item in geminiResult.CommentSentiment)
                        {
                            var comment = _unitOfWork.Comment.FindAll(x => x.Id == item.Id).FirstOrDefault();
                            if (comment != null)
                            {
                                comment.CommentSentimentType = item.sentiment;
                                comment.UpdatedDate = DateTime.Now;
                                _unitOfWork.Comment.Update(comment);
                            }
                        }
                        await _unitOfWork.CommitAsync();
                    }

                    post.MediaEffectType = (MediaEffect)mediaEffectScore;
                    post.MediaCrisisType = (MediaCrisis)mediaCrisisScore;
                    post.UpdatedDate = DateTime.Now;
                    _unitOfWork.Post.Update(post);
                    await _unitOfWork.CommitAsync();
                    //}
                }
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "lấy dữ liệu thành công.",
                    Data = commentEntities
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[FinalSentiment] Error in batch sentiment processing");
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống.",
                    Data = ex.Message
                };
            }
        }
    }
}