using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using SLMS.Domain.Command.Kafka;
using SLMS.Entity.EntityModel;
using System.Text;
using Newtonsoft.Json;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel.Kafka;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Threading;
using Microsoft.AspNetCore.SignalR;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Domain.Service.Implementation.Kafka;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.Helper.Kafka;
using Microsoft.Extensions.Logging;
using SLMS.Domain.Services.Implementation.Notifications;
using SLMS.Domain.Service.Interface.Notifications;
using Training.Data.Infrastructure.Implementation;

namespace SLMS.Domain.Job
{
    public class AutoJob : IJob
    {
        private readonly IServiceProvider _serviceProvider;

        private readonly KafkaSettingsViewModel _kafka;
        private readonly IDatabase _redis;
        private readonly IEventBusProducerService _kafkaProducerService;
        private readonly ILogger<AutoJob> _logger;

        public AutoJob(
            IServiceProvider serviceProvider,
            IUnitOfWork unitOfWork,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IConnectionMultiplexer redisConn,
            IEventBusProducerService kafkaProducerService,
            ILogger<AutoJob> logger) // <-- thêm vào đây
        {
            _serviceProvider = serviceProvider;
            _kafka = kafkaOptions.Value;
            _redis = redisConn.GetDatabase();
            _kafkaProducerService = kafkaProducerService;
            _logger = logger; // <-- gán vào field
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("[AutoJob] Bắt đầu kiểm tra các topic cần crawl...");
            try
            {

                using var scope = _serviceProvider.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                var now = DateTime.Now;
                var today = DateTime.Today;

                var currentTime = new TimeSpan(now.Hour, now.Minute, 0);
                var next10Min = currentTime.Add(new TimeSpan(0, 30, 0));
                if (now.Hour == 0 && now.Minute == 0)
                {
                    PartitionAwareProducer.ResetCounter();
                    _logger.LogInformation("[AutoJob] Reset Kafka RoundRobin Counter lúc 0h sáng.");
                }
                var topics = unitOfWork.Topic.GetQueryable().Where(t =>
                  (t.LastCrawlDate == null || t.LastCrawlDate < today)
                  && (t.Status == StatusCrawling.Pending || t.Status == StatusCrawling.Completed) && t.IsActive == true && t.IsAutoCrawler==true // thêm điều kiện ở đây
                ).ToList();
                var producerConfig = new ProducerConfig { BootstrapServers = _kafka.BootstrapServers };

                using var producer = new ProducerBuilder<string, string>(producerConfig).Build();

                foreach (var topic in topics)
                {
                    var settings = unitOfWork.TopicSetting
                     .FindAll(x => x.TopicId == topic.Id && x.IsActive)
                     .ToList();
                    if (settings == null) continue;
                    var shouldCrawl = settings.Any(s =>
                         s.CrawlTime >= currentTime &&
                         s.CrawlTime <= next10Min);

                    if (!shouldCrawl) continue;
                    var user = await unitOfWork.User.GetById(topic.UserId);
                    topic.Status = StatusCrawling.Running;
                    unitOfWork.Topic.Update(topic);
                    await unitOfWork.CommitAsync();
                    var topicModel = new TopicCrawlingViewmodel
                    {
                        Id = topic.Id,
                        Name = topic.Name,
                        Status = topic.Status,
                        LastCrawlDate = topic.LastCrawlDate,
                        SearchType = topic.SearchType,

                    };
                    await notificationService.CreateNotification(new Command.Notifications.CreateNotificationCommand
                    {
                        Title = "Thông báo mới",
                        Message = "Topic" + topicModel.Name + " đang được thu thập",
                        MessageCode = "CrawlingStatus",
                        SentDate = DateTime.Now,
                        NotificationType = 0,
                        Link = "",
                        UserIds = new List<Guid> { topicModel.UserId },
                        Data = topicModel,
                    });
                    var settingTypes = new[] {
                    "max_comment_per_post",
                    "max_post_per_object",
                    "max_post_per_crawl_topic"
                    };

                    var settingsDict = new Dictionary<string, string?>();

                    // lấy thông tin user

                    foreach (var type in settingTypes)
                    {
                        var systemSetting = await unitOfWork.SystemUserSetting
                            .GetQueryable()
                            .FirstOrDefaultAsync(s => s.Type == type);
                        if (isFreeTrial)
                        {
                            settingsDict[type] = systemSetting.DefaultValue;
                            continue;
                        }

                        if (systemSetting == null)
                        {
                            settingsDict[type] = null;
                            continue;
                        }

                        // nếu không phải trial → check user setting
                        var userSetting = await unitOfWork.UserSetting.GetQueryable()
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
                    await _kafkaProducerService.PublishRoundRobinAsync(_kafka.TopicCrawl, json);
                    _logger.LogInformation("[AutoJob] Đã gửi crawl request cho topic {TopicId}", topic.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AutoJob] Lỗi khi xử lý topic {TopicId}");
            }
        }
    }
}
