using Confluent.Kafka;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.ViewModel.Kafka;
using SLMS.Domain.Helper.Kafka;
using StackExchange.Redis;
using System;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Entity.EntityModel;
using SLMS.Domain.Command.Kafka;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.SignalR;
using SLMS.Domain.Services.Implementation.Notifications;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Service.Interface.Notifications;
using AutoMapper;

namespace SLMS.Domain.Service.Implementation.Kafka.Consumer
{
    public class KafkaCrawlingNotificationConsumerService : BackgroundService
    {
        private readonly IServiceProvider _scopeFactory;
        private readonly ILogger<KafkaCrawlingNotificationConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public KafkaCrawlingNotificationConsumerService(
            IServiceProvider scopeFactory,
            ILogger<KafkaCrawlingNotificationConsumerService> logger,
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
                await topicHelper.EnsureTopicExistsAsync(_kafka.CrawlingNotification);

                consumer.Subscribe(_kafka.CrawlingNotification);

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
                            var serviceProvider = scope.ServiceProvider;
                            var notificationService = serviceProvider.GetRequiredService<INotificationService>();
                            //var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();
                            var command = JsonConvert.DeserializeObject<TopicCrawlingViewmodel>(cr.Message.Value);
                            //var topic = await unitOfWork.Topic.GetById(command.Id);
                            await notificationService.CreateNotification( new Command.Notifications.CreateNotificationCommand
                            {
                                Title="Thông báo mới",
                                Message= "Chuyên đề " + command.Name +" đã được thu thập xong",
                                MessageCode="CrawlingStatus",
                                SentDate= DateTime.Now,
                                NotificationType=NotificationTypeEnum.Info,
                                Link="",
                                UserIds= new List<Guid> { command.UserId},
                                Data=command,
                            });
                            //await hubContext.Clients.All.SendAsync("CrawlingNotification", command);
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