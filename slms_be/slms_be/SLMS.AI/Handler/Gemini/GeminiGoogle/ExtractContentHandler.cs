using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel;
using SLMS.Entity.EntityModel;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiGoogle
{
    public class ExtractContentHandler : GetSentimentGoogleBaseHandler, IRequestHandler<ExtractContentCommand, ResponseViewModel>
    {
        private readonly ILogger<ExtractContentHandler> _logger;
        private readonly SendNotification _sendNotification;
        public ExtractContentHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            ILogger<ExtractContentHandler> logger)
            : base(unitOfWork, geminiApiSettings, apiKeyApiSettings, httpClient, sendNotification, tokenGeminiHelper, logger)
        {
            _logger = logger;
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(ExtractContentCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RawContent))
            {
                return new ResponseViewModel { StatusCode = "200", Data = string.Empty, Message = "Success" };
            }

            try
            {
                var settingPrompt = await _unitOfWork.Setting
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.Type.ToLower() == "extract-content");

                if (settingPrompt == null || string.IsNullOrWhiteSpace(settingPrompt.Content))
                {
                    _logger.LogError("[ExtractContent] No prompt template found for extract-content in database");
                    return new ResponseViewModel { StatusCode = "500", Data = request.RawContent, Message = "Prompt template not found in database" };
                }

                var prompt = settingPrompt.Content.Replace("{htmlContent}", request.RawContent);

                _logger.LogInformation("[ExtractContent] Calling Gemini API for extract content");

                var (result, isExceeded) = await SendPromptToGeminiAsync(prompt, request.TopicId, Guid.Empty);
                if (isExceeded)
                {
                    var existGemini = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Gemini"));
                    if (existGemini?.Status != ApikeyStatus.Exceeded)
                    {
                        existGemini.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(existGemini);
                        await _unitOfWork.CommitAsync();

                        //var topic = await _unitOfWork.Topic.GetById(request.TopicId);
                        //var notification = new ViewModel.Notifications.NotificationKafka
                        //{
                        //    Title = $"Chuyên đề {topic.Name}: Có lỗi xảy ra khi phân tích sắc thái bài viết.",
                        //    Message = $"API key gemini của bạn đã hết hạn. Vui lòng kiểm tra lại.",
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
                        StatusCode = "403",
                        Message = "Lỗi API Gemini: đã vượt quota hoặc bị giới hạn.",
                        Data = null
                    };
                }
                if (string.IsNullOrWhiteSpace(result))
                {
                    _logger.LogWarning("[ExtractContent] Empty response from Gemini, returning original content");
                    return new ResponseViewModel { StatusCode = "200", Data = request.RawContent, Message = "Success" };
                }

                return new ResponseViewModel { StatusCode = "200", Data = result, Message = "Success" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ExtractContent] Error extracting content");
                return new ResponseViewModel { StatusCode = "500", Data = request.RawContent, Message = ex.Message };
            }
        }
    }
}