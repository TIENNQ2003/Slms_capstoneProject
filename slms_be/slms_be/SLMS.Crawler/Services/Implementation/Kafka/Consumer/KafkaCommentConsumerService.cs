using Confluent.Kafka;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Helper.Kafka;
using SLMS.Crawler.Service.Interface.CrawlerTiktok;
using StackExchange.Redis;
using System;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Entity.EntityModel;
using SLMS.Crawler.Service.Interface.CrawlerYoutube;
using SLMS.Crawler.Command.Kafka;
using SLMS.Crawler.Command.CrawlerYoutube;
using Org.BouncyCastle.Asn1.Ocsp;
using AutoMapper;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace SLMS.Crawler.Service.Implementation.Kafka.Consumer
{
    public class KafkaCommentConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<KafkaCommentConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public KafkaCommentConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<KafkaCommentConsumerService> logger,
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
                await topicHelper.EnsureTopicExistsAsync(_kafka.CommentCrawl);
                consumer.Subscribe(_kafka.CommentCrawl);

                _logger.LogInformation("[KafkaCommentConsumer] Subscribed to topic: {Topic}", _kafka.CommentCrawl);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[KafkaCommentConsumer] Empty or null message received.");
                            continue;
                        }

                        _ = Task.Run(async () =>
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var serviceProvider = scope.ServiceProvider;

                            try
                            {
                                var command = JsonConvert.DeserializeObject<CrawlerCommentCommand>(cr.Message.Value);
                                if (command == null)
                                {
                                    _logger.LogWarning("[KafkaCommentConsumer] Failed to deserialize message: {Message}", cr.Message.Value);
                                    return;
                                }

                                var crawlingStatusHelper = serviceProvider.GetRequiredService<CrawlingStatusHelper>();

                                _logger.LogInformation("[KafkaCommentConsumer] Processing comment crawl for Platform: {Platform}, PostIds: {PostIds}",
                                    command.Platform, string.Join(", ", command.PostIds));

                                if (command.Platform == Platform.Tiktok)
                                {
                                    var tiktokService = serviceProvider.GetRequiredService<ICrawlerTiktokService>();
                                    await tiktokService.GetCommentsOfTiktokAsync(new GetCommentTiktokCommand
                                    {
                                        PostIds = command.PostIds,
                                        Platform = Platform.Tiktok,
                                        TopicId = command.TopicId,
                                        MaxCommentPerPost=command.MaxCommentPerPost,
                                    });
                                }
                                else if (command.Platform == Platform.Youtube)
                                {
                                    var youtubeService = serviceProvider.GetRequiredService<ICrawlerYoutubeService>();
                                    await youtubeService.GetCommentsOfYoutubeVideosAsync(new GetCommentYoutubeCommand
                                    {
                                        PostIds = command.PostIds,
                                        Platform = Platform.Youtube,
                                        TopicId = command.TopicId,
                                        MaxCommentPerPost = command.MaxCommentPerPost,
                                    });
                                }
                                else
                                {
                                    _logger.LogWarning("[KafkaCommentConsumer] Unsupported platform: {Platform}", command.Platform);
                                }

                                consumer.Commit(cr);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex,
                                    "[KafkaCommentConsumer] Error while processing message at Offset {Offset}, Topic: {Topic}",
                                    cr.TopicPartitionOffset, cr.Topic);
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[KafkaCommentConsumer] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[KafkaCommentConsumer] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[KafkaCommentConsumer] Consumer gracefully closed.");
            }, stoppingToken);
        }
    }
}
