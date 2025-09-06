using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Constant.SentimentPostPrompt;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiYoutube
{
    public class GetSentimentPostYoutubeHandler : GetSentimentYoutubeBaseHandler, IRequestHandler<GetSentimentPostYoutubeCommand, ResponseViewModel>
    {
        private readonly ILogger<GetSentimentPostYoutubeHandler> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly SendNotification _sendNotification;

        public GetSentimentPostYoutubeHandler(IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            ILogger<GetSentimentPostYoutubeHandler> logger,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            IServiceProvider serviceProvider,
            IConnectionMultiplexer redis) :
            base(unitOfWork,
                geminiApiSettings,
                apiKeyApiSettings,
                httpClient, sendNotification, tokenGeminiHelper, redis, logger)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(GetSentimentPostYoutubeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var topic = _unitOfWork.Topic.GetQueryable().FirstOrDefault(x => x.Id == request.TopicId);
                var promptSetting = _unitOfWork.Setting.GetQueryable().FirstOrDefault(s => s.Type == "post sentiment");

                var promptText = GeminiPostPrompt.BuildSentimentPrompt(promptSetting.Content, request.ListPostPromptCommand);
                var (jsonPostSentimentResponse, isExceeded) = await SendPromptToGeminiAsync(promptText, topic.Id, topic.UserId);
                if (isExceeded)
                {
                    var existGemini =  _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Note.Equals("Gemini"));
                    if (existGemini?.Status != ApikeyStatus.Exceeded)
                    {
                        existGemini.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(existGemini);
                        await _unitOfWork.CommitAsync();

                        //var notification = new ViewModel.Notifications.NotificationKafka
                        //{
                        //    Title = $"Chuyên đề {topic.Name}: Có lỗi xảy ra khi phân tích sắc thái bình luận.",
                        //    Message = $"Gemini api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                        //    MessageCode = "Notification",
                        //    SentDate = DateTime.Now,
                        //    NotificationType = NotificationTypeEnum.Alert,
                        //    Link = "",
                        //    UserIds = new List<Guid> { topic.UserId },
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

                try
                {
                    var sentimentResults = ParseSentimentResult(jsonPostSentimentResponse);
                    foreach (var (postId, sentiment) in sentimentResults)
                    {
                        var post = _unitOfWork.Post.GetQueryable().FirstOrDefault(x => x.Id == postId);
                        if (post != null)
                        {
                            post.SentimentType = (Sentiment)sentiment;
                            _unitOfWork.Post.Update(post);
                            await _unitOfWork.CommitAsync();
                        }
                    }
                    //var result = await _unitOfWork.CommitAsync();

                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Cập nhật thành công.",
                        Data = request
                    };

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[FinalSentiment] Error in batch sentiment processing");
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                        Data = request
                    };
                }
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