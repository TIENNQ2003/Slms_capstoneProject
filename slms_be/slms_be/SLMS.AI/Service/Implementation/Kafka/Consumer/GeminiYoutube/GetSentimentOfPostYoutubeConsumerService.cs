using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Helper.Kafka;
using SLMS.AI.Service.Interface.Gemini.GeminiYoutube;
using SLMS.AI.ViewModel.Kafka;
using System;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiYoutube
{
    public class GetSentimentOfPostYoutubeConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GetSentimentOfPostYoutubeConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public GetSentimentOfPostYoutubeConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<GetSentimentOfPostYoutubeConsumerService> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _kafka = kafkaOptions.Value;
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

                using var scopeForTopic = _scopeFactory.CreateScope();
                var topicHelper = new KafkaTopicHelper(scopeForTopic.ServiceProvider.GetRequiredService<IOptions<KafkaSettingsViewModel>>());
                await topicHelper.EnsureTopicExistsAsync(_kafka.SentimentPostTriggerYoutube);

                using var consumer = new ConsumerBuilder<string, string>(config).Build();

                consumer.Subscribe(_kafka.SentimentPostTriggerYoutube);

                _logger.LogInformation("[SentimentPostConsumer] Subscribed to topic: {Topic}", _kafka.SentimentPostTriggerYoutube);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[SentimentPostConsumer] Received empty or null message.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            GetSentimentPostCommand command = null;

                            try
                            {
                                using var scope = _scopeFactory.CreateScope();
                                var sentimentService = scope.ServiceProvider.GetRequiredService<IGeminiPostSentimentYoutubeService>();
                                var crawlingStatusHelper = scope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();

                                command = JsonConvert.DeserializeObject<GetSentimentPostCommand>(cr.Message.Value);

                                if (command != null)
                                {
                                    _logger.LogInformation("[SentimentPostConsumer] Processing sentiment for TopicId: {TopicId}, Posts: {PostCount}",
                                        command.TopicId, command.ListPostPromptCommand?.Count ?? 0);

                                    var result = await sentimentService.GetSentimentPostAsync(new GetSentimentPostYoutubeCommand
                                    {
                                        TopicId = command.TopicId,
                                        ListPostPromptCommand = command.ListPostPromptCommand,
                                    });

                                    consumer.Commit(cr);

                                    // ✅ LUÔN CHỈ TRỪ 1 - vì mỗi message chỉ đại diện cho 1 post completion
                                    // Dù ListPostPromptCommand có bao nhiêu item, đây vẫn chỉ là 1 unit of work
                                    await crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(command.TopicId, -1);

                                    _logger.LogInformation("[SentimentPostConsumer] ✅ COMPLETED 1 POST - TopicId: {TopicId}, Posts in batch: {PostCount}",
                                        command.TopicId, command.ListPostPromptCommand?.Count ?? 0);
                                }
                                else
                                {
                                    _logger.LogWarning("[SentimentPostConsumer] Failed to deserialize message: {Message}", cr.Message.Value);
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex,
                                    "[SentimentPostConsumer] Error processing message at offset {Offset}, topic: {Topic}",
                                    cr.TopicPartitionOffset, cr.Topic);

                                // ✅ Lỗi xử lý -> vẫn phải trừ 1 để không bị treo
                                if (command != null)
                                {
                                    using var errorScope = _scopeFactory.CreateScope();
                                    var crawlingStatusHelper = errorScope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();
                                    await crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(command.TopicId, -1);

                                    _logger.LogWarning("[SentimentPostConsumer] ❌ ERROR - decreased Redis by 1 for TopicId: {TopicId}",
                                        command.TopicId);
                                }
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[SentimentPostConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[SentimentPostConsumer] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[SentimentPostConsumer] Consumer closed.");
            }, stoppingToken);
        }
    }
}
