using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Helper.Kafka;
using SLMS.AI.Service.Interface.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel.Kafka;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiTiktok
{
    public class GetSentimentOfPostTiktokConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GetSentimentOfPostTiktokConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public GetSentimentOfPostTiktokConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<GetSentimentOfPostTiktokConsumerService> logger,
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
                using var consumer = new ConsumerBuilder<string, string>(config).Build();

                using var scopeForTopic = _scopeFactory.CreateScope();
                var topicHelper = new KafkaTopicHelper(scopeForTopic.ServiceProvider.GetRequiredService<IOptions<KafkaSettingsViewModel>>());
                await topicHelper.EnsureTopicExistsAsync(_kafka.SentimentPostTriggerTiktok);

                consumer.Subscribe(_kafka.SentimentPostTriggerTiktok);

                _logger.LogInformation("[SentimentPostConsumer] Subscribed to topic: {Topic}", _kafka.SentimentPostTriggerTiktok);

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
                                var sentimentService = scope.ServiceProvider.GetRequiredService<IGeminiPostSentimentTiktokService>();
                                var crawlingStatusHelper = scope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();

                                command = JsonConvert.DeserializeObject<GetSentimentPostCommand>(cr.Message.Value);

                                if (command != null)
                                {
                                    _logger.LogInformation("[SentimentPostConsumer] Processing sentiment for PostId: {PostId}");

                                    await sentimentService.GetSentimentPostAsync(new GetSentimentPostTiktokCommand
                                    {
                                        TopicId = command.TopicId,
                                        ListPostPromptCommand = command.ListPostPromptCommand
                                    });

                                    consumer.Commit(cr);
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
