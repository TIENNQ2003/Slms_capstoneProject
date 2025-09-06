using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.MediaEffect;
using SLMS.AI.Command.Notifications;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Helper.Kafka;
using SLMS.AI.Service.Interface.Gemini.GeminiMediaEffectSummary;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.AI.ViewModel.Kafka;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiMediaEffectSummary
{
    public class GetMediaEffectSummaryConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GetMediaEffectSummaryConsumer> _logger;
        private readonly KafkaSettingsViewModel _kafka;
        private readonly IEventBusProducerService _kafkaProducer;

        public GetMediaEffectSummaryConsumer(
            IServiceProvider serviceProvider,
            ILogger<GetMediaEffectSummaryConsumer> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IEventBusProducerService kafkaProducer)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _kafka = kafkaOptions.Value;
            _kafkaProducer = kafkaProducer;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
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

                var topicHelper = new KafkaTopicHelper(_serviceProvider.GetRequiredService<IOptions<KafkaSettingsViewModel>>());
                await topicHelper.EnsureTopicExistsAsync(_kafka.GetMediaEffectSummary);
                using var consumer = new ConsumerBuilder<string, string>(config).Build();
                consumer.Subscribe(_kafka.GetMediaEffectSummary);

                _logger.LogInformation("[GetMediaEffectSummary] Subscribed to topic: {Topic}", _kafka.GetMediaEffectSummary);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[GetMediaEffectSummary] Empty or null message received.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var mediaEffectSummaryService = scope.ServiceProvider.GetRequiredService<IGeminiMediaEffectSummaryService>();

                            var command = JsonConvert.DeserializeObject<MediaEffectPromptCommand>(cr.Message.Value);
                            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                            var post = await unitOfWork.Post.GetById(command.PostId);
                            var topic = await unitOfWork.Topic.GetById(post.TopicId);
                            try
                            {
                                if (command != null)
                                {
                                    _logger.LogInformation("[GetMediaEffectSummary] Processing media effect summary");
                                    var result = await mediaEffectSummaryService.AnalyzeMediaEffectSummary(new MediaEffectPromptCommand
                                    {
                                        PostId = command.PostId,
                                        Sentiments = command.Sentiments,

                                    });
                                    var completedNotification = new CreateNotificationCommand
                                    {
                                        MessageCode = "MediaEffectStatusUpdate",
                                        Title = "Đã phân tích xong!",
                                        Message = result.Message,
                                        NotificationType = Entity.EntityModel.NotificationTypeEnum.Info,
                                        UserIds = new List<Guid> { topic.UserId },
                                        SentDate = DateTime.Now,
                                        Data = new GetMediaEffectCommand
                                        {
                                            MessageCode = "MediaEffectStatusUpdate",
                                            RequestId = command.PostId.ToString(),
                                            Status = "completed",
                                            StatusCode = result.StatusCode,
                                            Message = result.Message,
                                            // ✅ FIX: Lấy Summary từ result.Data thay vì toàn bộ object
                                            Result = result.Data ?? post.MediaEffectSummary // Fallback từ DB nếu cần
                                        }
                                    };

                                    _logger.LogInformation("[GetMediaEffectSummary] Sending completed notification via Kafka: {@Payload}", completedNotification);
                                    await _kafkaProducer.PublishRadomAsync(_kafka.Notification, JsonConvert.SerializeObject(completedNotification));
                                }
                                else
                                {
                                    _logger.LogWarning("[GetMediaEffectSummary] Failed to deserialize message: {Message}", cr.Message.Value);
                                }

                                consumer.Commit(cr);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex,
                                    "[GetMediaEffectSummary] Error processing message at offset {Offset}, topic: {Topic}",
                                    cr.TopicPartitionOffset, cr.Topic);
                            }
                            finally
                            {
                                _logger.LogInformation("[GetMediaEffectSummary] Successfully get media effect summary");
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[GetMediaEffectSummary] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[GetMediaEffectSummary] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[GetMediaEffectSummary] Consumer closed.");
            }, stoppingToken);
        }
    }
}
