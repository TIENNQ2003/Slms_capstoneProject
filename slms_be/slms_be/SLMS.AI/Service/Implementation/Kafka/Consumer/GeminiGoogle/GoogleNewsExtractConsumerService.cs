using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Service.Interface.Gemini.GeminiGoogle;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel.Kafka;
using StackExchange.Redis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiGoogle
{
    public class GoogleNewsExtractConsumerService : BackgroundService
    {
        private IMapper _mapper;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GoogleNewsExtractConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public GoogleNewsExtractConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<GoogleNewsExtractConsumerService> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IMapper mapper)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _kafka = kafkaOptions.Value;
            _mapper = mapper;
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
                consumer.Subscribe(_kafka.GoogleNewsCrawled);

                _logger.LogInformation("[GoogleNewsExtractConsumer] Subscribed to topic: {Topic}", _kafka.GoogleNewsCrawled);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);
                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[GoogleNewsExtractConsumer] Received empty or null message.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            ExtractContentCommand message = null;
                            string mainContent = string.Empty;
                            string jsonMsg = string.Empty;
                            bool publishNeeded = false;

                            try {
                                using var scope = _scopeFactory.CreateScope();
                                var geminiNewsService = scope.ServiceProvider.GetRequiredService<IGeminiNewsService>();
                                var kafkaProducer = scope.ServiceProvider.GetRequiredService<IEventBusProducerService>();
                                var redisConn = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>();
                                var db = redisConn.GetDatabase();
                                var unitOfWork = scope.ServiceProvider.GetRequiredService<Training.Data.Infrastructure.Interfaces.IUnitOfWork>();

                                message = JsonConvert.DeserializeObject<ExtractContentCommand>(cr.Message.Value);
                                if (message == null) {
                                    _logger.LogWarning("[GoogleNewsExtractConsumer] Failed to deserialize message: {Message}", cr.Message.Value);
                                    return;
                                }

                                _logger.LogInformation("[GoogleNewsExtractConsumer] Extracting main content for PostId: {PostId}, TopicId: {TopicId}", message.Id, message.TopicId);

                                var response = await geminiNewsService.ExtractContentAsync(message);
                                mainContent = response?.Data?.ToString() ?? string.Empty;

                                publishNeeded = true;
                            }
                            catch (Exception ex) {
                                _logger.LogError(ex, "[GoogleNewsExtractConsumer] Error processing PostId: {PostId}", message?.Id);
                                publishNeeded = true; 
                            }
                            finally {
                                if (publishNeeded && message != null) {
                                    try {
                                        var kafkaProducer = _scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IEventBusProducerService>();

                                        var sentimentCommand = new AnalyzeSentimentCommand {
                                            Id = message.Id,
                                            MainContent = mainContent,
                                            TopicId = message.TopicId
                                        };

                                        jsonMsg = JsonConvert.SerializeObject(sentimentCommand);
                                        await kafkaProducer.PublishAsync(_kafka.GoogleNewsExtracted, jsonMsg);

                                        _logger.LogInformation("[GoogleNewsExtractConsumer] Always published extracted content to Kafka for PostId: {PostId}", message.Id);

                                        consumer.Commit(cr);
                                    }
                                    catch (Exception ex) {
                                        _logger.LogError(ex, "[GoogleNewsExtractConsumer] Failed to publish to Kafka in finally block for PostId: {PostId}", message?.Id);
                                    }
                                }
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[GoogleNewsExtractConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[GoogleNewsExtractConsumer] Unexpected error in consumer loop.");
                    }
                }
                consumer.Close();
                _logger.LogInformation("[GoogleNewsExtractConsumer] Consumer closed.");
            }, stoppingToken);
        }
    }
}
