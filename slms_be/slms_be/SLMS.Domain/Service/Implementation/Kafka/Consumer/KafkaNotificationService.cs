using AutoMapper;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Helper.Kafka;
using SLMS.Domain.Service.Interface.Notifications;
using SLMS.Domain.ViewModel.Kafka;
using SLMS.Domain.ViewModel.Notifications;
using SLMS.Domain.ViewModel.Topics;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Kafka.Consumer
{
    public class KafkaNotificationService : BackgroundService
    {
        private readonly IServiceProvider _scopeFactory;
        private readonly ILogger<KafkaNotificationService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public KafkaNotificationService(
            IServiceProvider scopeFactory,
            ILogger<KafkaNotificationService> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IConnectionMultiplexer redis
        )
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
                await topicHelper.EnsureTopicExistsAsync(_kafka.Notification);

                consumer.Subscribe(_kafka.Notification);

                _logger.LogInformation("[KafkaCrawlingNotificationConsumerService] Subscribed to topic: {Topic}", _kafka.CrawlingNotification);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[KafkaCrawlingNotificationConsumerService] Empty or null message received.");
                            continue;
                        }

                        try
                        {
                            using var scope = _scopeFactory.CreateScope();
                            //var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();
                            var command = JsonConvert.DeserializeObject<NotificationKafka>(cr.Message.Value);
                            TopicCrawlingViewmodel topicData = null;
                            if (command.MessageCode == "CrawlingStatus" && command.Data != null)
                            {
                                topicData = JsonConvert.DeserializeObject<TopicCrawlingViewmodel>(command.Data.ToString());
                            }
                            var serviceProvider = scope.ServiceProvider;
                            var notificationService = serviceProvider.GetRequiredService<INotificationService>();
                            //var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();
                            //var topic = await unitOfWork.Topic.GetById(command.Id);
                            var listUserId = new List<Guid>();
                            await notificationService.CreateNotification(new Command.Notifications.CreateNotificationCommand
                            {
                                Title = command.Title,
                                Message = command.Message,
                                MessageCode = command.MessageCode,
                                SentDate = DateTime.Now,
                                NotificationType = command.NotificationType,
                                Link = "",
                                UserIds = command.UserIds,
                                Data = topicData,
                            });
                            consumer.Commit(cr);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "[KafkaCrawlingNotificationConsumerService] Error while processing message at Offset {Offset}, Topic: {Topic}",
                                cr.TopicPartitionOffset, cr.Topic);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[KafkaCrawlingNotificationConsumerService] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[KafkaCrawlingNotificationConsumerService] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[KafkaCrawlingNotificationConsumerService] Consumer gracefully closed.");
            }, stoppingToken);
        }
    }
}
