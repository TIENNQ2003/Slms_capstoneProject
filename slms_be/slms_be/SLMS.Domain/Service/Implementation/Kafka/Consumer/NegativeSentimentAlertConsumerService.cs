using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.ViewModel.Kafka;
using SLMS.Domain.Helper.Kafka;
using SLMS.Domain.Service.Interface.Report;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using SLMS.Domain.ViewModel.Email;
using AutoMapper;

namespace SLMS.Domain.Service.Implementation.Kafka.Consumer
{
    public class NegativeSentimentAlertConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NegativeSentimentAlertConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;

        public NegativeSentimentAlertConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<NegativeSentimentAlertConsumerService> logger,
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
                await topicHelper.EnsureTopicExistsAsync("topic.sentiment.negative");
                consumer.Subscribe("topic.sentiment.negative");

                _logger.LogInformation("[NegativeSentimentAlertConsumerService] Subscribed to topic: topic.sentiment.negative");

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);

                        if (cr?.Message == null || string.IsNullOrWhiteSpace(cr.Message.Value))
                        {
                            _logger.LogWarning("[NegativeSentimentAlertConsumerService] Empty or null message received.");
                            continue;
                        }

                        try
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var serviceProvider = scope.ServiceProvider;
                            var gmailService = serviceProvider.GetRequiredService<IGmailSenderService>();
                            var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

                            var alertData = JsonConvert.DeserializeObject<NegativeSentimentAlertViewModel>(cr.Message.Value);

                            var user = await unitOfWork.User.GetById((Guid)alertData.UserId);
                            if (user != null)
                            {
                                await gmailService.SendNegativeSentimentEmailAsync(alertData, user.Email, user.FullName);
                                _logger.LogInformation("[NegativeSentimentAlertConsumerService] Sent negative sentiment alert email to {Email} for topic {TopicId}",
                                    user.Email, alertData?.TopicId);
                            }
                            else
                            {
                                _logger.LogWarning("[NegativeSentimentAlertConsumerService] User not found for UserId: {UserId}", alertData.UserId);
                            }

                            consumer.Commit(cr);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "[NegativeSentimentAlertConsumerService] Error while processing message at Offset {Offset}, Topic: {Topic}",
                                cr.TopicPartitionOffset, cr.Topic);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "[NegativeSentimentAlertConsumerService] Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[NegativeSentimentAlertConsumerService] Unexpected error in consumer loop.");
                    }
                }

                consumer.Close();
                _logger.LogInformation("[NegativeSentimentAlertConsumerService] Consumer gracefully closed.");
            }, stoppingToken);
        }
    }
}