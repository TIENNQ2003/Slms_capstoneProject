using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Service.Interface.Gemini.GeminiGoogle;
using SLMS.AI.ViewModel.Kafka;
using StackExchange.Redis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiGoogle
{
    public class GoogleNewsSentimentConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GoogleNewsSentimentConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public GoogleNewsSentimentConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<GoogleNewsSentimentConsumerService> logger,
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
                consumer.Subscribe(_kafka.GoogleNewsExtracted);

                _logger.LogInformation("[GoogleNewsSentimentConsumer] Subscribed to topic: {Topic}", _kafka.GoogleNewsExtracted);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[GoogleNewsSentimentConsumer] Received empty or null message.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            AnalyzeSentimentCommand message = null;

                            try
                            {
                                using var scope = _scopeFactory.CreateScope();
                                var geminiNewsService = scope.ServiceProvider.GetRequiredService<IGeminiNewsService>();
                                var crawlingStatusHelper = scope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();
                                message = JsonConvert.DeserializeObject<AnalyzeSentimentCommand>(cr.Message.Value);


                                if (message != null) {
                                    _logger.LogInformation("[GoogleNewsSentimentConsumer] Analyzing sentiment for PostId: {PostId}, TopicId: {TopicId}", message.Id, message.TopicId);

                                    var response = await geminiNewsService.AnalyzeSentimentAsync(message);

                                    if (response.StatusCode == "200") {
                                        _logger.LogInformation("[GoogleNewsSentimentConsumer] Successfully analyzed sentiment for PostId: {PostId}", message.Id);
                                    }
                                    else {
                                        _logger.LogWarning("[GoogleNewsSentimentConsumer] Failed to analyze sentiment for PostId: {PostId}, Status: {Status}", message.Id, response.StatusCode);
                                    }
                                    await crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(message.TopicId, -1);
                                    consumer.Commit(cr);
                                }
                                else {
                                    _logger.LogWarning("[SentimentPostConsumer] Failed to deserialize message: {Message}", cr.Message.Value);
                                }
                            }
                            catch (Exception ex)
                            {
                                if (message != null) {
                                    using var errorScope = _scopeFactory.CreateScope();
                                    var crawlingStatusHelper = errorScope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();
                                    await crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(message.TopicId, -1);

                                    _logger.LogWarning("[SentimentPostConsumer] ❌ ERROR - decreased Redis by 1 for TopicId: {TopicId}",
                                        message.TopicId);
                                }
                                _logger.LogError(ex, "[GoogleNewsSentimentConsumer] Error processing PostId: {PostId}", message?.Id);
                            }

                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[GoogleNewsSentimentConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[GoogleNewsSentimentConsumer] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[GoogleNewsSentimentConsumer] Consumer closed.");
            }, stoppingToken);
        }
    }
}
