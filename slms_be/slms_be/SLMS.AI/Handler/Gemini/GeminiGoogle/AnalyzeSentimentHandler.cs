using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.Notifications;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiGoogle
{
    public class AnalyzeSentimentHandler : GetSentimentGoogleBaseHandler, IRequestHandler<AnalyzeSentimentCommand, ResponseViewModel>
    {
        private readonly ILogger<AnalyzeSentimentHandler> _logger;
        private readonly SendNotification _sendNotification;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;

        public AnalyzeSentimentHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            CrawlingStatusHelper crawlingStatusHelper,
            ILogger<AnalyzeSentimentHandler> logger)
            : base(unitOfWork, geminiApiSettings, apiKeyApiSettings, httpClient, sendNotification, tokenGeminiHelper, logger)
        {
            _logger = logger;
            _sendNotification = sendNotification;
            _crawlingStatusHelper = crawlingStatusHelper;
        }

        public async Task<ResponseViewModel> Handle(AnalyzeSentimentCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.MainContent))
            {
                return new ResponseViewModel { StatusCode = "200", Data = "Neutral", Message = "Success" };
            }

            try
            {
                var settingPrompt = await _unitOfWork.Setting.GetQueryable()
                .FirstOrDefaultAsync(x => x.Type.ToLower() == "news sentiment", cancellationToken);
                // Get post by id and update database
                var post = await _unitOfWork.Post.GetQueryable()
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
                if (post == null)
                {
                    //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    _logger.LogWarning("[AnalyzeSentiment] Post with Id {PostId} not found", request.Id);
                    return new ResponseViewModel { StatusCode = "404", Data = "Neutral", Message = "Post not found" };
                }


                if (settingPrompt == null || string.IsNullOrWhiteSpace(settingPrompt.Content))
                {
                    _logger.LogError("[AnalyzeSentiment] No prompt template found for news sentiment in database");
                    //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    return new ResponseViewModel { StatusCode = "500", Data = "Neutral", Message = "Prompt template not found in database" };
                }

                var prompt = settingPrompt.Content.Replace("{mainContent}", request.MainContent);

                _logger.LogInformation("[AnalyzeSentiment] Calling Gemini API for sentiment analysis");

                var (result, isExceeded) = await SendPromptToGeminiAsync(prompt, request.TopicId, Guid.Empty);
                if (isExceeded)
                {
                    var existGemini = await _unitOfWork.ApiKey.GetQueryable().FirstOrDefaultAsync(x => x.Note.Equals("Gemini"));
                    if (existGemini?.Status != ApikeyStatus.Exceeded)
                    {
                        existGemini.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(existGemini);
                        await _unitOfWork.CommitAsync();

                        //var topic =await _unitOfWork.Topic.GetById(request.TopicId);
                        //    var notification = new NotificationKafka
                        //    {
                        //        Title = $"Chuyên đề {topic.Name}: Có lỗi xảy ra khi phân tích sắc thái bài viết.",
                        //        Message = $"Gemini API của bạn đã hết hạn. Vui lòng kiểm tra lại.",
                        //        MessageCode = "Notification",
                        //        SentDate = DateTime.Now,
                        //        NotificationType = NotificationTypeEnum.Alert,
                        //        Link = "",
                        //        UserIds = new List<Guid> { topic.UserId },
                        //        Data = null,
                        //    };
                        //    await _sendNotification.SendNotificationToUser(notification);
                    }

                    //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);

                    return new ResponseViewModel
                    {
                        StatusCode = "403",
                        Message = "Lỗi API Gemini: đã vượt quota hoặc bị giới hạn.",
                        Data = null
                    };
                }
                if (string.IsNullOrWhiteSpace(result))
                {
                    //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                    _logger.LogWarning("[AnalyzeSentiment] Empty response from Gemini, returning Neutral");
                    return new ResponseViewModel { StatusCode = "200", Data = "Neutral", Message = "Success" };
                }

                var sentiment = result.Trim();
                Sentiment sentimentEnum = Sentiment.Neutral;

                if (sentiment.Equals("Positive", StringComparison.OrdinalIgnoreCase))
                {
                    sentimentEnum = Sentiment.Positive;
                }
                else if (sentiment.Equals("Negative", StringComparison.OrdinalIgnoreCase))
                {
                    sentimentEnum = Sentiment.Negative;
                }

                post.Content = request.MainContent;
                post.SentimentType = sentimentEnum;
                _unitOfWork.Post.Update(post);
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("[AnalyzeSentiment] Updated PostId: {PostId} with sentiment: {Sentiment}", post.Id, sentimentEnum);

                //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                _logger.LogInformation("[AnalyzeSentiment] CrawlingStatusHelper invoked for TopicId: {TopicId}", request.TopicId);

                return new ResponseViewModel { StatusCode = "200", Data = sentiment, Message = "Success" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AnalyzeSentiment] Error analyzing sentiment");
                //await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -1);
                return new ResponseViewModel { StatusCode = "500", Data = "Neutral", Message = ex.Message };
            }
        }
    }
}