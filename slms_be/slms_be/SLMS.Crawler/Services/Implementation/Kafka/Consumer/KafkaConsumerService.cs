using Confluent.Kafka;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Helper.Kafka;
using SLMS.Crawler.Service.Interface.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.CrawlerTiktok;
using SLMS.Crawler.Service.Interface.CrawlerYoutube;
using SLMS.Crawler.Services.Implementation.Notifications;
using SLMS.Domain.Command.Kafka;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Service.Interface.Kafka;
using Training.Data.Infrastructure.Implementation;
using Microsoft.EntityFrameworkCore;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Encryption;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using AutoMapper;

namespace SLMS.Crawler.Service.Implementation.Kafka.Consumer
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly KafkaSettingsViewModel _kafka;
        private readonly ApiKeyApiSettings _apiKeyApiSettings;

        public KafkaConsumerService(
            IServiceScopeFactory scopeFactory,
            ILogger<KafkaConsumerService> logger,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _kafka = kafkaOptions.Value;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() =>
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
                consumer.Subscribe(_kafka.TopicCrawl);
                _logger.LogInformation("Consumer started, topic: {Topic}", _kafka.TopicCrawl);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);
                        if (cr?.Message?.Value == null) continue;

                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await DispatchMessageAsync(cr.Message.Value);
                                consumer.Commit(cr);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error processing message at {Offset}", cr.TopicPartitionOffset);
                            }
                        }, stoppingToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Consume error: {Reason}", ex.Error.Reason);
                    }
                }

                consumer.Close();
            }, stoppingToken);
        }

        private async Task DispatchMessageAsync(string messageJson)
        {
            var crawlCommand = JsonConvert.DeserializeObject<CrawlRequestCommand>(messageJson);
            if (crawlCommand == null)
            {
                _logger.LogWarning("Failed to deserialize CrawlRequestCommand.");
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var provider = scope.ServiceProvider;

            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var redis = provider.GetRequiredService<IConnectionMultiplexer>().GetDatabase();
            var topic = await unitOfWork.Topic.GetById(crawlCommand.TopicId);

            if (topic == null)
            {
                _logger.LogWarning("Topic not found: {TopicId}", crawlCommand.TopicId);
                return;
            }

            // Kiểm tra trạng thái topic trước khi crawl
            if (await ShouldStopCrawlingAsync(crawlCommand.TopicId))
            {
                _logger.LogInformation("Topic {TopicId} đã được dừng, bỏ qua dispatch", crawlCommand.TopicId);
                return;
            }

            // Lấy danh sách platform thực tế được sử dụng trong topic
            var usedPlatforms = await GetUsedPlatformsAsync(unitOfWork, topic);

            // Chỉ init quota cho các platform thực sự được sử dụng
            await InitializeQuotaForUsedPlatformsAsync(unitOfWork, redis, topic, usedPlatforms);

            var kafkaProducer = provider.GetRequiredService<IEventBusProducerService>();
            var topicHelper = new KafkaTopicHelper(provider.GetRequiredService<IOptions<KafkaSettingsViewModel>>());
            var tiktokService = provider.GetRequiredService<ICrawlerTiktokService>();
            var youtubeService = provider.GetRequiredService<ICrawlerYoutubeService>();
            var googleService = provider.GetRequiredService<IGoogleNewsScraperService>();

            string redisRunKey = $"run_topic_{crawlCommand.TopicId}";
            await topicHelper.EnsureTopicExistsAsync(_kafka.TopicCrawl);

            if (topic.SearchType == 0)
            {
                await redis.StringSetAsync(redisRunKey, "8");
                await kafkaProducer.PublishRadomAsync(_kafka.TopicTriggerFacebook, messageJson);

                // Chạy tuần tự thay vì song song để kiểm soát tốt hơn
                await RunPlatformCrawlerAsync(() => tiktokService.SearchVideosTiktokByKeywordAsync(new Command.CrawlerTiktok.GetVieoBykeywordCommand
                {
                    TopicId = crawlCommand.TopicId,
                    PublishDateAfter = crawlCommand.PublishDateAfter,
                    MaxCommentPerPost = crawlCommand.MaxCommentPerPost,
                    MaxPostPerObject = crawlCommand.MaxPostPerObject,
                    MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                }), "Tiktok", crawlCommand.TopicId);

                // Kiểm tra lại trước khi chạy YouTube
                if (await ShouldStopCrawlingAsync(crawlCommand.TopicId))
                {
                    _logger.LogInformation("Stopping YouTube crawling due to previous platform error for Topic {TopicId}", crawlCommand.TopicId);
                    return;
                }

                await RunPlatformCrawlerAsync(() => youtubeService.SearchVideosYoutubeByKeywordAsync(new Command.CrawlerYoutube.GetVideoByKeywordCommand
                {
                    TopicId = crawlCommand.TopicId,
                    PublishAfter = crawlCommand.PublishDateAfter,
                    MaxCommentPerPost = crawlCommand.MaxCommentPerPost,
                    MaxPostPerObject = crawlCommand.MaxPostPerObject,
                    MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                }), "YouTube", crawlCommand.TopicId);

                // Kiểm tra lại trước khi chạy Google
                if (await ShouldStopCrawlingAsync(crawlCommand.TopicId))
                {
                    _logger.LogInformation("Stopping Google crawling due to previous platform error for Topic {TopicId}", crawlCommand.TopicId);
                    return;
                }

                await RunPlatformCrawlerAsync(() => googleService.SearchAndScrapeGoogleNewsAsync(new Command.CrawlerGoogle.SearchGoogleNewsQuery
                {
                    TopicId = crawlCommand.TopicId,
                    PublishedDateAfter = crawlCommand.PublishDateAfter,
                    MaxPostPerObject = crawlCommand.MaxPostPerObject,
                    MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                }), "Website", crawlCommand.TopicId);
            }
            else
            {
                var topicObjects = unitOfWork.TopicObject.FindAll(x => x.TopicId == topic.Id && x.IsActive).ToList();
                await redis.StringSetAsync(redisRunKey, (topicObjects.Count * 2).ToString());
                await kafkaProducer.PublishRadomAsync(_kafka.TopicTriggerFacebook, messageJson);
                using var errorScope = _scopeFactory.CreateScope();
                var crawlingStatusHelper = errorScope.ServiceProvider.GetRequiredService<CrawlingStatusHelper>();
                foreach (var topicObject in topicObjects)
                {
                    // Kiểm tra trước mỗi object
                    if (await ShouldStopCrawlingAsync(crawlCommand.TopicId))
                    {
                        _logger.LogInformation("Stopping object crawling due to previous error for Topic {TopicId}", crawlCommand.TopicId);
                        break;
                    }

                    var obj = await unitOfWork.Object.GetById(topicObject.ObjectId);
                    if (obj == null) continue;

                    switch (obj.ObjectPlatform)
                    {
                        case Platform.Tiktok:
                            await RunPlatformCrawlerAsync(() => tiktokService.GetUserVideosTiktokAsync(new Command.CrawlerTiktok.GetUserVideosCommand
                            {
                                TopicId = crawlCommand.TopicId,
                                ObjectId = topicObject.ObjectId,
                                PublishDateAfter = crawlCommand.PublishDateAfter,
                                MaxCommentPerPost = crawlCommand.MaxCommentPerPost,
                                MaxPostPerObject = crawlCommand.MaxPostPerObject,
                                MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                            }), "Tiktok", crawlCommand.TopicId);
                            break;

                        case Platform.Youtube:
                            await RunPlatformCrawlerAsync(() => youtubeService.GetChannelVideosYoutubeAsync(new Command.CrawlerYoutube.GetChannelCommand
                            {
                                ObjectId = topicObject.ObjectId,
                                TopicId = crawlCommand.TopicId,
                                PublishAfter = crawlCommand.PublishDateAfter,
                                MaxCommentPerPost = crawlCommand.MaxCommentPerPost,
                                MaxPostPerObject = crawlCommand.MaxPostPerObject,
                                MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                            }), "YouTube", crawlCommand.TopicId);
                            break;

                        case Platform.Website:
                            await RunPlatformCrawlerAsync(() => googleService.SearchAndScrapeGoogleNewsAsync(new Command.CrawlerGoogle.SearchGoogleNewsQuery
                            {
                                TopicId = crawlCommand.TopicId,
                                ObjectId = topicObject.ObjectId,
                                PublishedDateAfter = crawlCommand.PublishDateAfter,
                                MaxPostPerObject = crawlCommand.MaxPostPerObject,
                                MaxPostPerCrawlTopic = crawlCommand.MaxPostPerCrawlTopic,
                            }), "Website", crawlCommand.TopicId);
                            break;
                    }
                }
            }
        }
        private async Task EnsurePlatformQuotaInitializedAsync(
        IUnitOfWork unitOfWork,
        IDatabase redis,
        Topics topic,
        string name,
        string apiKeyNote)
        {
            string keyLimit = $"total_request_{name}Limit";
            string keyUsed = $"total_request_Used{name}";
            string keyUsedTopic = $"total_request_Used{name}_Topic_{topic.Id}";

            // Luôn lấy API key mới nhất cho mỗi lần cào
            var availableKey = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                         && x.Note.Equals(apiKeyNote)
                         && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                // Set expiration time cho các Redis keys (ví dụ: 24 giờ)
                var expiration = TimeSpan.FromHours(24);

                // Reset các giá trị trong Redis khi bắt đầu cào
                await redis.StringSetAsync(keyLimit, availableKey.QuotaLimit.ToString(), expiration);
                await redis.StringSetAsync(keyUsed, "0", expiration);
                await redis.StringSetAsync(keyUsedTopic, "0", expiration);

                _logger.LogInformation("Reset quota for {Platform}: Limit={Limit}, Topic={TopicId}, Expiry={Hours}h",
                    name, availableKey.QuotaLimit, topic.Id, expiration.TotalHours);
            }
            else
            {
                _logger.LogWarning("No available API key found for {Platform}", name);
            }
        }
        private async Task CleanupTopicRedisKeysAsync(Guid topicId)
        {
            using var scope = _scopeFactory.CreateScope();
            var redis = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>().GetDatabase();

            var platforms = new[] { "Tiktok", "Youtube", "Google", "GoogleAI", "Apify" };
            var keysToDelete = new List<string>();

            foreach (var platform in platforms)
            {
                keysToDelete.Add($"total_request_{platform}Limit");
                keysToDelete.Add($"total_request_Used{platform}");
                keysToDelete.Add($"total_request_Used{platform}_Topic_{topicId}");
            }

            // Thêm run key
            keysToDelete.Add($"run_topic_{topicId}");

            // Xóa tất cả keys liên quan đến topic
            foreach (var key in keysToDelete)
            {
                await redis.KeyDeleteAsync(key);
            }

            _logger.LogInformation("Cleaned up Redis keys for completed Topic {TopicId}: {KeyCount} keys deleted",
                topicId, keysToDelete.Count);
        }
        private async Task RunPlatformCrawlerAsync(Func<Task> action, string platform, Guid topicId)
        {
            // Kiểm tra trước khi chạy
            if (await ShouldStopCrawlingAsync(topicId))
            {
                _logger.LogInformation("{Platform} Crawling bị dừng cho Topic {TopicId} do topic đã hoàn thành", platform, topicId);
                return;
            }

            _logger.LogInformation("{Platform} Crawling started for Topic {TopicId}", platform, topicId);
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while crawling {Platform} for Topic {TopicId}", platform, topicId);

                await CleanupTopicRedisKeysAsync(topicId);
            }
        }

        private async Task<bool> ShouldStopCrawlingAsync(Guid topicId)
        {
            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var redis = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>().GetDatabase();

            // Kiểm tra Redis key có tồn tại không
            string redisRunKey = $"run_topic_{topicId}";
            var redisValue = await redis.StringGetAsync(redisRunKey);
            if (!redisValue.HasValue)
            {
                _logger.LogInformation("Topic {TopicId} đã được dừng, bỏ qua crawling", topicId);
            }
            var topic = await unitOfWork.Topic.GetById(topicId);
            if (topic?.Status == StatusCrawling.Completed)
            {
                _logger.LogInformation("Topic {TopicId} đã hoàn thành, bỏ qua crawling", topicId);
                return true;
            }
            return false;
        }

        private async Task<HashSet<string>> GetUsedPlatformsAsync(IUnitOfWork unitOfWork, Topics topic)
        {
            var usedPlatforms = new HashSet<string>();

            if (topic.SearchType == 0) // Search by keyword
            {
                usedPlatforms.Add("Youtube");
                usedPlatforms.Add("Tiktok");
                usedPlatforms.Add("Facebook");
                usedPlatforms.Add("Google");
                usedPlatforms.Add("Apify");
            }
            else
            {
                var topicObjects = await unitOfWork.TopicObject
                    .GetQueryable()
                    .Include(to => to.Object) // Ensure Object is loaded
                    .Where(x => x.TopicId == topic.Id && x.IsActive)
                    .ToListAsync();

                foreach (var topicObject in topicObjects)
                {
                    if (topicObject.Object != null)
                    {
                        switch (topicObject.Object.ObjectPlatform)
                        {
                            case Platform.Tiktok:
                                usedPlatforms.Add("Tiktok");
                                break;
                            case Platform.Facebook:
                                usedPlatforms.Add("Facebook");
                                break;
                            case Platform.Youtube:
                                usedPlatforms.Add("Youtube");
                                break;
                            case Platform.Website:
                                usedPlatforms.Add("Google");
                                usedPlatforms.Add("Apify");
                                break;
                        }
                    }
                }
            }

            _logger.LogInformation("Topic {TopicId} sử dụng các platform: {Platforms}",
                topic.Id, string.Join(", ", usedPlatforms));

            return usedPlatforms;
        }

        // Method mới để init quota chỉ cho các platform được sử dụng
        private async Task InitializeQuotaForUsedPlatformsAsync(
            IUnitOfWork unitOfWork,
            IDatabase redis,
            Topics topic,
            HashSet<string> usedNote)
        {
            var platformMappings = new Dictionary<string, (Platform platform, string apiNote)>
    {
        { "Tiktok", (Platform.Tiktok, "Tiktok scraper") },
        { "Youtube", (Platform.Youtube, "Youtube scraper") },
        { "Facebook", (Platform.Facebook, "Facebook scraper") },
        { "Apify", (Platform.Website, "Apify crawl") },
        { "Google", (Platform.Website, "News scraper") }
    };

            // Luôn init GoogleAI và Apify nếu có content processing
            var alwaysInitPlatforms = new[]
            {
        ("GoogleAI", "Gemini"),
    };

            // Init quota cho các platform được sử dụng
            foreach (var note in usedNote)
            {
                if (platformMappings.TryGetValue(note, out var mapping))
                {
                    await EnsurePlatformQuotaInitializedAsync(unitOfWork, redis, topic, note, mapping.apiNote);
                }
            }

            // Init quota cho các platform luôn cần thiết (GoogleAI, Apify)
            foreach (var (name, apiNote) in alwaysInitPlatforms)
            {
                await EnsurePlatformQuotaInitializedAsync(unitOfWork, redis, topic, name, apiNote);
            }

        }
    }
}
