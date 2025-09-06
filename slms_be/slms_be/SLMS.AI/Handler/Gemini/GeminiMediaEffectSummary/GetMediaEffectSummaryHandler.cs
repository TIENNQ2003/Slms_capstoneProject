using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Handler.Gemini.GeminiYoutube;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiMediaEffectSummary
{
    public class GetMediaEffectSummaryHandler : GeminiMediaEffectSummaryBaseHandler, IRequestHandler<MediaEffectPromptCommand, ResponseViewModel>
    {
        private readonly SendNotification _sendNotification;
        public GetMediaEffectSummaryHandler(IUnitOfWork unitOfWork, IOptions<GeminiApiSettings> geminiApiSettings, IOptions<ApiKeyApiSettings> apiKeyApiSettings,
                   HttpClient httpClient,
                   SendNotification sendNotification,
                    TokenGeminiHelper tokenGeminiHelper)
            : base(unitOfWork,
                     geminiApiSettings,
                     apiKeyApiSettings,
                     httpClient,
                     sendNotification,
                     tokenGeminiHelper)
        {
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(MediaEffectPromptCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var post = await _unitOfWork.Post.GetQueryable().FirstOrDefaultAsync(x => x.Id == request.PostId, cancellationToken);
                if (post == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy bài viết.",
                        Data = null
                    };
                }

                // ✅ IMPROVED: Check if topic exists
                var topic = await _unitOfWork.Topic.GetQueryable().FirstOrDefaultAsync(x => x.Id == post.TopicId, cancellationToken);
                if (topic == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy chủ đề.",
                        Data = null
                    };
                }

                var userId = topic.UserId;

                // ✅ IMPROVED: Validate sentiments
                if (request.Sentiments == null || !request.Sentiments.Any())
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Danh sách sentiment không thể rỗng.",
                        Data = null
                    };
                }

                var (check, isExceeded) = await GetMediaEffectSummary(request, userId);

                if (isExceeded)
                {
                    var existGemini = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Gemini"), cancellationToken);
                    if (existGemini?.Status != ApikeyStatus.Exceeded)
                    {
                        existGemini.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(existGemini);
                        await _unitOfWork.CommitAsync();

                        var notification = new ViewModel.Notifications.NotificationKafka
                        {
                            Title = $"Có lỗi xảy ra khi phân tích hiệu ứng truyền thông.",
                            Message = $"API key gemini của bạn đã hết hạn. Vui lòng kiểm tra lại api",
                            MessageCode = "Notification",
                            SentDate = DateTime.Now,
                            NotificationType = NotificationTypeEnum.Alert,
                            Link = "",
                            UserIds = new List<Guid> { userId },
                            Data = null,
                        };
                        await _sendNotification.SendNotificationToUser(notification);
                    }

                    return new ResponseViewModel
                    {
                        StatusCode = "429",
                        Message = "Lỗi API Gemini: đã vượt quota hoặc bị giới hạn.",
                        Data = null
                    };
                }

                // ✅ IMPROVED: Check if analysis was successful
                if (check == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = "Không thể phân tích hiệu ứng truyền thông.",
                        Data = null
                    };
                }

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Phân tích hiệu ứng truyền thông thành công",
                    Data = check.Summary
                };
            }
            catch (Exception ex)
            {
                var isApiExpired = ex.Message.Contains("API key hết hạn");
                return new ResponseViewModel
                {
                    StatusCode = isApiExpired ? "429" : "500",
                    Message = isApiExpired ? "API Google Gemini đã hết hạn, vui lòng kiểm tra lại." : "Đã xảy ra lỗi hệ thống: ",
                    Data = ex.Message
                };
            }
        }
    }
}