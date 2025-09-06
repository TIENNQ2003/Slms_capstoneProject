using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.ApiKeys;
using SLMS.AI.Command.Notifications;
using SLMS.AI.Helper.Kafka;
using SLMS.AI.Service.Interface.ApiKey;
using SLMS.AI.Service.Interface.Kafka; // Assuming you have Kafka producer interface
using SLMS.AI.ViewModel.Kafka;
using SLMS.Entity.EntityModel;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.CheckApiKeyStatusConsumer
{
    public class CheckApiKeyStatusConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CheckApiKeyStatusConsumer> _logger;
        private readonly KafkaSettingsViewModel _kafka;
        private readonly IEventBusProducerService _kafkaProducer; // Add Kafka producer

        public CheckApiKeyStatusConsumer(
            IServiceProvider serviceProvider,
            ILogger<CheckApiKeyStatusConsumer> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IEventBusProducerService kafkaProducer) // Inject Kafka producer instead of HubContext
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _kafka = kafkaOptions.Value;
            _kafkaProducer = kafkaProducer;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[CheckApiKeyStatusConsumer] ExecuteAsync called - Starting consumer");
            return Task.Run(async () =>
            {
                var config = new ConsumerConfig
                {
                    GroupId = _kafka.ConsumerGroupId,
                    BootstrapServers = _kafka.BootstrapServers,
                    AutoOffsetReset = AutoOffsetReset.Latest,
                    EnableAutoCommit = _kafka.EnableAutoCommit,
                    MaxPollIntervalMs = _kafka.MaxPollIntervalMs,
                };
                using var consumer = new ConsumerBuilder<string, string>(config).Build();

                var topicHelper = new KafkaTopicHelper(_serviceProvider.GetRequiredService<IOptions<KafkaSettingsViewModel>>());
                await topicHelper.EnsureTopicExistsAsync(_kafka.CheckApiKeyStatus);

                consumer.Subscribe(_kafka.CheckApiKeyStatus);

                _logger.LogInformation("[CheckApiKeyStatusConsumer] Subscribed to topic: {Topic}", _kafka.CheckApiKeyStatus);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[CheckApiKeyStatusConsumer] Empty or null message received.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var checkApiKeyStatusService = scope.ServiceProvider.GetRequiredService<IApiKeyService>();

                            var messageData = JsonConvert.DeserializeObject<dynamic>(cr.Message.Value);
                            string requestId = messageData?.RequestId;
                            string userId = messageData?.UserId;
                            Guid apiKeyId = messageData?.Id;

                            try
                            {
                                if (messageData != null)
                                {
                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Processing API key status check for RequestId: {RequestId}, ApiKeyId: {ApiKeyId}", requestId, apiKeyId);

                                    // Send processing notification via Kafka to SLMS.API
                                    var processingNotification = new CreateNotificationCommand
                                    {
                                        MessageCode = "ApiKeyStatusUpdate",
                                        Title = "Cập nhật API",
                                        Message = "Đang kiểm tra trạng thái API...",
                                        NotificationType = NotificationTypeEnum.Info,
                                        SentDate = DateTime.Now,
                                        UserIds = new List<Guid> { Guid.Parse(userId) },
                                        Data = new ApiKeyStatusData
                                        {
                                            MessageCode = "ApiKeyStatusUpdate",
                                            RequestId = requestId,
                                            Status = "processing",
                                            StatusCode = "200",
                                            Message = "Đang kiểm tra trạng thái API...",
                                            ApiKeyId = apiKeyId.ToString(),
                                        }
                                    };

                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Sending processing notification via Kafka: {@Payload}", processingNotification);

                                    // Send to SLMS.API via Kafka
                                    await _kafkaProducer.PublishRadomAsync(_kafka.Notification, JsonConvert.SerializeObject(processingNotification));
                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Sent processing notification to Kafka topic: {Topic}", _kafka.Notification);

                                    // Process API key check
                                    var result = await checkApiKeyStatusService.CheckApiKeyStatus(
                                        new CheckApiKeyStatusCommand { Id = apiKeyId });

                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] API check completed with result: {@Result}", result);

                                    // Send completed notification via Kafka to SLMS.API
                                    var completedNotification = new CreateNotificationCommand
                                    {
                                        MessageCode = "ApiKeyStatusUpdate",
                                        Title = "Cập nhật API",
                                        Message = result.Message,
                                        NotificationType = NotificationTypeEnum.Info,
                                        UserIds = new List<Guid> { Guid.Parse(userId) },
                                        SentDate = DateTime.Now,
                                        Data = new ApiKeyStatusData
                                        {
                                            MessageCode = "ApiKeyStatusUpdate",
                                            RequestId = requestId,
                                            Status = "completed",
                                            StatusCode = result.StatusCode,
                                            Message = result.Message,
                                            ApiKeyId = apiKeyId.ToString(),
                                            Result = result.Data
                                        }
                                    };

                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Sending completed notification via Kafka: {@Payload}", completedNotification);

                                    // Send to SLMS.API via Kafka
                                    await _kafkaProducer.PublishRadomAsync(_kafka.Notification, JsonConvert.SerializeObject(completedNotification));
                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Sent completed notification to Kafka topic: {Topic}", _kafka.Notification);

                                    _logger.LogInformation("[CheckApiKeyStatusConsumer] Successfully processed RequestId: {RequestId}", requestId);
                                }
                                else
                                {
                                    _logger.LogError("[CheckApiKeyStatusConsumer] Failed to deserialize message: {Message}", cr.Message.Value);

                                    var errorNotification = new CreateNotificationCommand
                                    {
                                        MessageCode = "ApiKeyStatusUpdate",
                                        Title = "Cập nhật API",
                                        Message = "Failed to deserialize message",
                                        NotificationType = NotificationTypeEnum.Alert,
                                        SentDate = DateTime.Now,
                                        UserIds = new List<Guid> { Guid.Parse(userId) },
                                        Data = new ApiKeyStatusData
                                        {
                                            MessageCode = "ApiKeyStatusUpdate",
                                            RequestId = requestId,
                                            Status = "error",
                                            StatusCode = "400",
                                            Message = "Failed to deserialize message",
                                            ApiKeyId = apiKeyId.ToString(),
                                        }
                                    };

                                    await _kafkaProducer.PublishRadomAsync(_kafka.Notification, JsonConvert.SerializeObject(errorNotification));
                                }

                                consumer.Commit(cr);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex,
                                    "[CheckApiKeyStatusConsumer] Error processing message at offset {Offset}, topic: {Topic}. RequestId: {RequestId}, ApiKeyId: {ApiKeyId}",
                                    cr.TopicPartitionOffset, cr.Topic, requestId, apiKeyId);

                                // Send error notification via Kafka to SLMS.API
                                var errorNotification = new CreateNotificationCommand
                                {
                                    MessageCode = "ApiKeyStatusUpdate",
                                    Title = "Cập nhật API",
                                    Message = $"Lỗi khi xử lý: {ex.Message}",
                                    NotificationType = NotificationTypeEnum.Alert,
                                    SentDate = DateTime.Now,
                                    UserIds = new List<Guid> { Guid.Parse(userId) },
                                    Data = new ApiKeyStatusData
                                    {
                                        MessageCode = "ApiKeyStatusUpdate",
                                        RequestId = requestId,
                                        Status = "error",
                                        StatusCode = "500",
                                        Message = $"Lỗi khi xử lý: {ex.Message}",
                                        ApiKeyId = apiKeyId.ToString(),
                                    }
                                };

                                _logger.LogInformation("[CheckApiKeyStatusConsumer] Sending error notification via Kafka: {@Payload}", errorNotification);
                                await _kafkaProducer.PublishRadomAsync(_kafka.Notification, JsonConvert.SerializeObject(errorNotification));
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[CheckApiKeyStatusConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[CheckApiKeyStatusConsumer] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[CheckApiKeyStatusConsumer] Consumer closed.");
            }, stoppingToken);
        }
    }
}