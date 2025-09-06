using MediatR;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.GeminiPrompt;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.AI.ViewModel.Kafka;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.Helper.Constant.CalculateMediaEffect;
using SLMS.AI.Helper.Constant.CalculateMediaCrisis;
using System.Text.Json;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Helper.ApiKey;
using Microsoft.EntityFrameworkCore;
using SLMS.AI.Command.Gemini.GeminiYoutube;

namespace SLMS.AI.Handler.Gemini.GeminiFaceBook
{
    public class GetSentimentCommentFaceBookHandler : GetSentimentFaceBookBaseHandler, IRequestHandler<GetSentimentCommentFacebookCommand, ResponseViewModel>
    {
        private readonly ILogger<GetSentimentCommentFaceBookHandler> _logger;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        //private readonly IServiceProvider _serviceProvider;
        private readonly SendNotification _sendNotification;
        public GetSentimentCommentFaceBookHandler(IUnitOfWork unitOfWork, IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            ILogger<GetSentimentCommentFaceBookHandler> logger
             , IEventBusProducerService kafkaProducerService,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            HttpClient httpClient,
            SendNotification sendNotification,
             TokenGeminiHelper tokenGeminiHelper
            //,
            //IServiceProvider serviceProvider
            ) : base(unitOfWork, geminiApiSettings, apiKeyApiSettings, httpClient, sendNotification, tokenGeminiHelper)
        {
            _logger = logger;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            //_serviceProvider = serviceProvider;
            _sendNotification = sendNotification;
        }

        public async Task<ResponseViewModel> Handle(GetSentimentCommentFacebookCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var topicEntity = await _unitOfWork.Topic.GetById(request.TopicId);
                var post = _unitOfWork.Post.GetQueryable().Include(x => x.Topic).FirstOrDefault(x => x.Id == request.PostId);
                var allComments = request.CommentMap.Values.ToList();

                if (!allComments.Any()) return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "No Comment"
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
                        //    Message = $"API key gemini của bạn đã hết hạn. Vui lòng kiểm tra lại.",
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
                        StatusCode = "403",
                        Message = "Lỗi API Gemini: đã vượt quota hoặc bị giới hạn.",
                        Data = null
                    };
                }

                var sentimentList = ExtractSentimentDistribution(geminiResult.CommentSentiment);
                
                Dictionary<string, int>? reactionDetailDict = null;
                if (post != null && !string.IsNullOrWhiteSpace(post.ReactionDetail))
                {
                    try
                    {
                        reactionDetailDict = JsonSerializer.Deserialize<Dictionary<string, int>>(post.ReactionDetail);
                    }
                    catch (JsonException ex)
                    {
                    }
                }

                var mediaEffectScore = CalculateMediaEffect.GetMediaEffect(
                   Platform.Facebook,
                   sentimentList,
                   post.ViewCount,
                   post.ReactionCount,
                   post.CommentCount,
                   post.ReshareCount,
                   reactionDetailDict);

                var mediaCrisisScore = CalculateMediaCrisis.GetMediaCrisis(
                    Platform.Facebook,
                    sentimentList,
                    post.ViewCount,
                    post.ReactionCount,
                    post.CommentCount,
                    post.ReshareCount,
                    reactionDetailDict,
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
                    Message = "lấy dữ liệu thành công",
                    Data = commentEntities
                };
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PostProcess] Error processing postId {PostId}", request.PostId);
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Xử lý thất bại hoặc không có kết quả.",
                    Data = null
                };
            }
        }
    }
}
