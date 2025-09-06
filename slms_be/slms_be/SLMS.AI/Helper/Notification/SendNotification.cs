using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel.Kafka;
using SLMS.AI.ViewModel.Notifications;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Helper.Notification
{
    public class SendNotification
    {
        private readonly ILogger<SendNotification> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly KafkaSettingsViewModel _kafka;

        public SendNotification(
            ILogger<SendNotification> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<KafkaSettingsViewModel> kafkaOptions)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _kafka = kafkaOptions.Value;
        }

        public async Task SendNotificationToUser(NotificationKafka notificationRequest)
        {
            try
            {
                _logger.LogInformation("Sending notification to users. Title: {Title}, Message: {Message}, Users: {UserIds}",
                    notificationRequest.Title,
                    notificationRequest.Message,
                    notificationRequest.NotificationType,
                    notificationRequest.UserIds != null ? string.Join(",", notificationRequest.UserIds) : "null");

                using var scope = _scopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var kafkaProducer = scope.ServiceProvider.GetRequiredService<IEventBusProducerService>();

                string notificationRequestModel = JsonConvert.SerializeObject(notificationRequest);

                await kafkaProducer.PublishRadomAsync(_kafka.Notification, notificationRequestModel);

                _logger.LogInformation("Notification published successfully to Kafka topic '{Topic}'. Payload: {Payload}",
                    _kafka.CrawlingNotification,
                    notificationRequestModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to publish notification to Kafka topic '{Topic}'. Title: {Title}, Users: {UserIds}",
                    _kafka.CrawlingNotification,
                    notificationRequest?.Title ?? "Unknown",
                    notificationRequest?.UserIds != null ? string.Join(",", notificationRequest.UserIds) : "null");
            }
        }
    }
}
