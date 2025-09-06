using Confluent.Kafka;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Command.CrawlerData;
using SLMS.Domain.Command.Kafka;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.Service.Interface.Notifications;
using SLMS.Domain.Services.Implementation.Notifications;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Kafka;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.CrawlerData
{
    public class CrawlerDataHandler : CrawlerDataBaseHandler, IRequestHandler<CrawlerDataCommand, ResponseViewModel>
    {
        private readonly IDatabase _redis;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        public readonly INotificationService _notificationService;
        public CrawlerDataHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IServiceProvider serviceProvider,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IConnectionMultiplexer redisConn,
            IHubContext<NotificationHub> hubContext,
            IEventBusProducerService kafkaProducerService,
            INotificationService notificationService
        ) : base(unitOfWork, httpContext, serviceProvider)
        {
            _redis = redisConn.GetDatabase();
            _hubContext = hubContext;
            _kafkaProducerService = kafkaProducerService;
            _notificationService = notificationService;
            if (kafkaOptions?.Value == null)
            {
                Console.WriteLine("❌ kafkaOptions.Value is NULL – check appsettings.json and DI registration");
            }
            else
            {
                _kafka = kafkaOptions.Value;
                Console.WriteLine($"✅ Kafka settings loaded: BootstrapServers = {kafkaOptions.Value.BootstrapServers}");
            }
        }
        public async Task<ResponseViewModel> Handle(CrawlerDataCommand request, CancellationToken cancellationToken)
        {
            var topic = await _unitOfWork.Topic.GetById(request.TopicId);
            if (topic == null)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = $"chuyên đề {request.TopicId} không tồn tại.",
                    Data = null
                };
            }
            if (topic.Status == StatusCrawling.Running)
            {
                return new ResponseViewModel
                {
                    StatusCode = "409",
                    Message = $"chuyên đề {request.TopicId} đang được chạy data.",
                    Data = null
                };
            }
            var user = await _unitOfWork.User.GetById(topic.UserId);
            //bool isFreeTrial = user?.IsFreeTrial == true;
            //if (isFreeTrial)
            //{
            //    if (user.MaxCrawlTime == 0)
            //    {
            //        return new ResponseViewModel
            //        {
            //            StatusCode = "403",
            //            Message = $"Tài khoản của bạn đã hết lượt cào miễn phí.",
            //            Data = null
            //        };
            //    }
            //    user.MaxCrawlTime = user.MaxCrawlTime - 1;
            //    _unitOfWork.User.Update(user);
            //    await _unitOfWork.CommitAsync();
            //}
            topic.Status = StatusCrawling.Running;
            _unitOfWork.Topic.Update(topic);
            await _unitOfWork.CommitAsync();
            var topicModel = new TopicCrawlingViewmodel
            {
                Id = topic.Id,
                UserId = topic.UserId,
                Name = topic.Name,
                LastCrawlDate = topic.LastCrawlDate,
                SearchType = topic.SearchType,
                Status=topic.Status

            };

            //var topic = await unitOfWork.Topic.GetById(command.Id);
            await _notificationService.CreateNotification(new Command.Notifications.CreateNotificationCommand
            {
                Title = "Thông báo mới",
                Message = "Chuyên đề: " + topicModel.Name + " đang được thu thập",
                MessageCode = "CrawlingStatus",
                SentDate = DateTime.Now,
                NotificationType = 0,
                Link = "",
                UserIds = new List<Guid> { topicModel.UserId },
                Data = topicModel,
            });
            try
            {
                var settingTypes = new[] {
                "max_comment_per_post",
                "max_post_per_object",
                "max_post_per_crawl_topic"
                };

                var settingsDict = new Dictionary<string, string?>();

                // lấy thông tin user
                
                foreach (var type in settingTypes)
                {
                    var systemSetting = await _unitOfWork.SystemUserSetting
                        .GetQueryable()
                        .FirstOrDefaultAsync(s => s.Type == type);
                    //if (isFreeTrial)
                    //{
                    //    settingsDict[type] = systemSetting.DefaultValue;
                    //    continue;
                    //}

                    if (systemSetting == null)
                    {
                        settingsDict[type] = null;
                        continue;
                    }

                    // nếu không phải trial → check user setting
                    var userSetting = await _unitOfWork.UserSetting.GetQueryable()
                        .Where(u => u.SystemUserSettingId == systemSetting.Id && u.CreatedBy == topic.UserId)
                        .FirstOrDefaultAsync();

                    settingsDict[type] = !string.IsNullOrWhiteSpace(userSetting?.Value)
                        ? userSetting.Value
                        : systemSetting.DefaultValue;
                }
                var cmd = new CrawlRequestCommand
                {
                    TopicId = topic.Id,
                    PublishDateAfter = topic.CrawlDateFrom,
                    MaxCommentPerPost = settingsDict["max_comment_per_post"],
                    MaxPostPerObject = settingsDict["max_post_per_object"],
                    MaxPostPerCrawlTopic = settingsDict["max_post_per_crawl_topic"]
                };
                string json = JsonConvert.SerializeObject(cmd);
                string messageKey = topic.Id.ToString();

                await _kafkaProducerService.PublishRoundRobinAsync(_kafka.TopicCrawl, json);

                //await _kafkaProducerService.PublishRadomAsync(_kafka.TopicTriggerFacebook, json);

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = $"Dữ liệu đang được thu thập {request.TopicId}.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Exception while producing: {ex.Message}",
                    Data = ex
                };
            }
        }
    }
}
