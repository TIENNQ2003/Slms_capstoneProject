using MediatR;
using Microsoft.AspNetCore.SignalR;
using MediatR;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.Service.Implementation.Notifications;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.ViewModel.Balance;
using SLMS.AI.ViewModel.Kafka;
using SLMS.AI.ViewModel.Notifications;
using SLMS.Crawler.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using Training.Data.Infrastructure.Interfaces;
using SLMS.AI.ViewModel.Email;

namespace SLMS.AI.Helper.CrawlingStatus
{
    public class CrawlingStatusHelper
    {
        private readonly IDatabase _redis;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<CrawlingStatusHelper> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly KafkaSettingsViewModel _kafka;
        private readonly SendNotification _sendNotification;

        public CrawlingStatusHelper(
            IConnectionMultiplexer redis,
            IHubContext<NotificationHub> hubContext,
            ILogger<CrawlingStatusHelper> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            SendNotification sendNotification)
        {
            _redis = redis.GetDatabase();
            _hubContext = hubContext;
            _logger = logger;
            _scopeFactory = scopeFactory;
            _kafka = kafkaOptions.Value;
            _sendNotification = sendNotification;
        }
        public async Task ResetCrawlCountAndUpdateTopicStatusAsync(Guid topicId)
        {
            string redisRunKey = $"run_topic_{topicId}";
            await _redis.KeyDeleteAsync(redisRunKey);

            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var kafkaProducer = scope.ServiceProvider.GetRequiredService<IEventBusProducerService>();
            // Update topic status về completed
            var topic = await unitOfWork.Topic.GetById(topicId);
            if (topic != null)
            {
                topic.Status = StatusCrawling.Completed;
                topic.LastCrawlDate = DateTime.Now;
                unitOfWork.Topic.Update(topic);
                await unitOfWork.CommitAsync();

                string topicModelEntity = JsonConvert.SerializeObject(topic);
                await kafkaProducer.PublishRadomAsync(_kafka.CrawlingNotification, topicModelEntity);
            }
        }

        public async Task DecreaseCrawlCountAndUpdateTopicStatusAsync(Guid topicId, int value)
        {
            string redisKey = $"run_topic_{topicId}";

            if (string.IsNullOrEmpty(redisKey) || _redis == null)
                return;

            try
            {
                // Lua script đảm bảo atomic
                string luaScript = @"
            local val = redis.call('GET', KEYS[1])
            if val then
                val = tonumber(val)
                val = val + tonumber(ARGV[1])
                if val <= 0 then
                    redis.call('DEL', KEYS[1])
                    return 0
                else
                    redis.call('SET', KEYS[1], tostring(val))
                    return val
                end
            end
            return nil
        ";

                var result = await _redis.ScriptEvaluateAsync(luaScript, new RedisKey[] { redisKey }, new RedisValue[] { value });

                if (result.IsNull)
                {
                    _logger.LogWarning("Redis key {Key} not found or invalid value", redisKey);
                    return;
                }

                int newValue = (int)result;

                if (newValue == 0)
                {
                    _logger.LogInformation("Deleted redis key {Key} because count <= 0", redisKey);

                    using var scope = _scopeFactory.CreateScope();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var kafkaProducer = scope.ServiceProvider.GetRequiredService<IEventBusProducerService>();

                    var topic = await unitOfWork.Topic.GetQueryable()
                        .FirstOrDefaultAsync(t => t.Id == topicId);
                    if (topic != null)
                    {
                        topic.Status = StatusCrawling.Completed;
                        topic.LastCrawlDate = DateTime.Now;
                        unitOfWork.Topic.Update(topic);
                        await unitOfWork.CommitAsync();

                        var googleNewsApiKeyEntity = await GetAvailableGoogleNewsApiKeyAsync(unitOfWork);
                        var apifyApiKeyEntity = await GetAvailableApifyApiKeyAsync(unitOfWork);
                        var tikokApiKeyEntity = await GetAvailableTiktokApiKeyAsync(unitOfWork);
                        var youtubeApiKeyEntity = await GetAvailableYoutubeApiKeyAsync(unitOfWork);

                        var userIds = await unitOfWork.User.GetQueryable().Where(x => x.IsActive && (x.IsAdmin == true || x.Id == topic.UserId)).Select(x => x.Id).ToListAsync();
                        if (googleNewsApiKeyEntity.Status == ApikeyStatus.Exceeded)
                        {
                            var notificationGoogle = new ViewModel.Notifications.NotificationKafka
                            {
                                Title = "Cảnh báo",
                                Message = $"Google api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                MessageCode = "Notification",
                                SentDate = DateTime.Now,
                                NotificationType = NotificationTypeEnum.Alert,
                                Link = "",
                                UserIds = userIds,
                                Data = "",
                            };
                            await _sendNotification.SendNotificationToUser(notificationGoogle);
                        }

                        if (apifyApiKeyEntity.Status == ApikeyStatus.Exceeded)
                        {
                            var notificationApify = new ViewModel.Notifications.NotificationKafka
                            {
                                Title = "Cảnh báo",
                                Message = $"Apify api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                MessageCode = "Notification",
                                SentDate = DateTime.Now,
                                NotificationType = NotificationTypeEnum.Alert,
                                Link = "",
                                UserIds = userIds,
                                Data = "",
                            };
                            await _sendNotification.SendNotificationToUser(notificationApify);
                        }

                        if (tikokApiKeyEntity.Status == ApikeyStatus.Exceeded)
                        {
                            var notificationTiktok = new ViewModel.Notifications.NotificationKafka
                            {
                                Title = "Cảnh báo",
                                Message = $"Tiktok api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                MessageCode = "Notification",
                                SentDate = DateTime.Now,
                                NotificationType = NotificationTypeEnum.Alert,
                                Link = "",
                                UserIds = userIds,
                                Data = "",
                            };
                            await _sendNotification.SendNotificationToUser(notificationTiktok);
                        }

                        if (youtubeApiKeyEntity.Status == ApikeyStatus.Exceeded)
                        {
                            var notificationYoutube = new ViewModel.Notifications.NotificationKafka
                            {
                                Title = "Cảnh báo",
                                Message = $"Youtube api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                                MessageCode = "Notification",
                                SentDate = DateTime.Now,
                                NotificationType = NotificationTypeEnum.Alert,
                                Link = "",
                                UserIds = userIds,
                                Data = "",
                            };
                            await _sendNotification.SendNotificationToUser(notificationYoutube);
                        }

                        var topicModel = new TopicCrawlingViewmodel
                        {
                            Id = topic.Id,
                            UserId = topic.UserId,
                            Name = topic.Name,
                            LastCrawlDate = topic.LastCrawlDate,
                            SearchType = topic.SearchType,
                            Status = StatusCrawling.Completed
                        };
                        string topicModelJson = JsonConvert.SerializeObject(topicModel);
                        var notification = new ViewModel.Notifications.NotificationKafka
                        {
                            Title = "Thông báo mới",
                            Message = "Chuyên đề " + topicModel.Name + " đã được thu thập xong",
                            MessageCode = "CrawlingStatus",
                            SentDate = DateTime.Now,
                            NotificationType = 0,
                            Link = "",
                            UserIds = new List<Guid> { topicModel.UserId },
                            Data = topicModelJson,
                        };
                        //await kafkaProducer.PublishRadomAsync(_kafka.CrawlingNotification, topicModelEntity);
                        await _sendNotification.SendNotificationToUser(notification);

                        var platforms = new[]
                        {
                            new { Note = "Tiktok scraper", Endpoint = "/rapidadpi/tiktok", Prefix = "Tiktok" },
                            new { Note = "Youtube scraper", Endpoint = "/youtube/v3", Prefix = "Youtube" },
                            new { Note = "News scraper", Endpoint = "/googlenews", Prefix = "Google" },
                            new { Note = "Apify crawl", Endpoint = "/apify", Prefix = "Apify" },
                            new { Note = "Facebook scraper", Endpoint = "/rapidapi/facebook", Prefix = "Facebook" },
                        };

                        foreach (var platform in platforms)
                        {
                            await HandlePlatformQuotaAsync(unitOfWork, topic, platform.Note, platform.Endpoint, platform.Prefix);
                        }

                        await AnalyzeSentimentAndSendAlertAsync(unitOfWork, topic, kafkaProducer);

                    }
                }
                else
                {
                    _logger.LogInformation("Decremented redis key {Key} to {Value}", redisKey, newValue);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update Redis key {Key}", redisKey);
            }
        }
        private async Task HandlePlatformQuotaAsync(IUnitOfWork unitOfWork, Topics topic, string platformNote, string endpoint, string redisPrefix)
        {
            string redisKeyRequestTotal = $"total_request_{redisPrefix}Limit";
            string redisKeyRequestUsed = $"total_request_Used{redisPrefix}";
            string redisKeyRequestUsed_Topic = $"total_request_Used{redisPrefix}_Topic_{topic.Id}";

            var requestUsed_Topic = await _redis.StringGetAsync(redisKeyRequestUsed_Topic);
            if (!requestUsed_Topic.HasValue || !int.TryParse(requestUsed_Topic, out int requestInTopic) || requestInTopic <= 0)
                return;

            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals(platformNote)
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey == null)
            {
                _logger.LogWarning("Không tìm thấy API key hợp lệ cho {Platform}", platformNote);
                return;
            }

            availableKey.QuotaUsed += requestInTopic;
            unitOfWork.ApiKey.Update(availableKey);

            var usageLog = new ApiKeyUsages
            {
                ApiKeyId = availableKey.Id,
                UsedUnit = requestInTopic,
                Endpoint = endpoint,
                IsActive = true,
            };
            unitOfWork.ApiKeyUsage.Insert(usageLog);
            await unitOfWork.CommitAsync();

            var topicToCheck = await unitOfWork.Topic.GetQueryable()
                .FirstOrDefaultAsync(x => x.Status == StatusCrawling.Running && x.UserId == topic.UserId);

            if (topicToCheck == null)
            {
                await _redis.KeyDeleteAsync(redisKeyRequestUsed_Topic);
                await _redis.KeyDeleteAsync(redisKeyRequestUsed);
                await _redis.KeyDeleteAsync(redisKeyRequestTotal);
            }

            double usageRate = (double)availableKey.QuotaUsed.GetValueOrDefault() / availableKey.QuotaLimit.Value;

            if (usageRate >= 0.9)
            {
                var notification = new NotificationKafka
                {
                    Title = "Cảnh báo",
                    Message = $"API key {platformNote} của bạn sắp hết hạn",
                    MessageCode = "Notification",
                    SentDate = DateTime.Now,
                    NotificationType = NotificationTypeEnum.Warning,
                    Link = "",
                    UserIds = new List<Guid> { topic.UserId },
                    Data = availableKey,
                };

                await _sendNotification.SendNotificationToUser(notification);
                _logger.LogInformation("Sent quota warning for API key {Id} ({Platform}) - {UsagePercent}%", availableKey.Id, platformNote, usageRate * 100);
            }
        }

        private async Task AnalyzeSentimentAndSendAlertAsync(IUnitOfWork unitOfWork, Topics topic, IEventBusProducerService kafkaProducer)
        {
            try
            {
                _logger.LogInformation("Checking negative sentiment posts for topic {TopicId}: {TopicName}", topic.Id, topic.Name);

                var negativePosts = await unitOfWork.Post.GetQueryable()
                    .Where(p => p.TopicId == topic.Id && p.SentimentType == Sentiment.Negative)
                    .ToListAsync();

                if (!negativePosts.Any())
                {
                    _logger.LogInformation("No negative posts found for topic {TopicId}", topic.Id);
                    return;
                }

                var alertModel = new NegativeSentimentAlertViewModel
                {
                    TopicId = topic.Id,
                    TopicName = topic.Name,
                    UserId = topic.UserId,
                    NegativePostCount = negativePosts.Count,
                };

                string alertPayload = JsonConvert.SerializeObject(alertModel);
                await kafkaProducer.PublishAsync("topic.sentiment.negative", alertPayload);

                _logger.LogInformation("Sent negative sentiment alert for topic {TopicId}: {NegativeCount} negative posts found",
                    topic.Id, negativePosts.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AnalyzeSentimentAndSendAlertAsync for topic {TopicId}", topic.Id);
            }
        }
        public async Task<ApiKeys?> GetAvailableGoogleNewsApiKeyAsync(IUnitOfWork unitOfWork)
        {
            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Note.Equals("News scraper"))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                return availableKey;
            }
            return null;
        }

        public async Task<ApiKeys?> GetAvailableApifyApiKeyAsync(IUnitOfWork unitOfWork)
        {
            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Note.Equals("Apify crawl"))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                return availableKey;
            }
            return null;
        }
        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableYoutubeApiKeyAsync(IUnitOfWork unitOfWork)
        {
            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Note.Equals("Youtube scraper"))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                if (availableKey != null)
                {
                    return availableKey;
                }
            }
            return null;
        }

        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableTiktokApiKeyAsync(IUnitOfWork unitOfWork)
        {
            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Note.Equals("Tiktok scraper"))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                if (availableKey != null)
                {
                    return availableKey;
                }
            }
            return null;
        }
    }
}
