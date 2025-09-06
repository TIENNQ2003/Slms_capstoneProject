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
    public class GetSentimentOfCommentTiktokConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GetSentimentOfCommentTiktokConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public GetSentimentOfCommentTiktokConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<GetSentimentOfCommentTiktokConsumerService> logger,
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
                await topicHelper.EnsureTopicExistsAsync(_kafka.SentimentCommentTriggerTiktok);
                consumer.Subscribe(_kafka.SentimentCommentTriggerTiktok);

                _logger.LogInformation("[SentimentCommentConsumer] Subscribed to topic: {Topic}", _kafka.SentimentCommentTriggerTiktok);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[SentimentCommentConsumer] Empty or null message received.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            GetSentimentCommentCommand command = null;

                            try
                            {
                                using var scope = _scopeFactory.CreateScope();
                                var commentService = scope.ServiceProvider.GetRequiredService<IGeminiCommentSentimentTiktokService>();
                                var crawlingStatusHelper = scope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();

                                command = JsonConvert.DeserializeObject<GetSentimentCommentCommand>(cr.Message.Value);

                                if (command != null)
                                {
                                    _logger.LogInformation("[SentimentCommentConsumer] Processing sentiment for PostId: {PostId}", command.PostId);

                                    await commentService.GetSentimentCommentAsync(new GetSentimentCommentTiktokCommand
                                    {
                                        TopicId = command.TopicId,
                                        CommentCount = command.CommentCount,
                                        Content = command.Content,
                                        LikeCount = command.LikeCount,
                                        PostId = command.PostId,
                                        ViewCount = command.ViewCount,
                                        CommentMap = command.CommentMap,
                                    });

                                    consumer.Commit(cr);
                                    await crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(command.TopicId, -1);
                                        _logger.LogInformation("[SentimentCommentConsumer] CrawlingStatusHelper updated for TopicId: {TopicId}", command.TopicId);
                                    _logger.LogInformation("[SentimentCommentConsumer] Processing complete for PostId: {PostId}", command.PostId);
                                }
                                else
                                {
                                    _logger.LogWarning("[SentimentCommentConsumer] Failed to deserialize message: {Message}", cr.Message.Value);
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex,
                                    "[SentimentCommentConsumer] Error processing message: {RawMessage}", cr.Message.Value);
                            }

                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[SentimentCommentConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[SentimentCommentConsumer] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[SentimentCommentConsumer] Consumer closed.");
            }, stoppingToken);
        }
    }
}