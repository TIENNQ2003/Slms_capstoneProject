using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Job
{
    public class CleanRedisJob : IJob
    {
        private readonly ILogger<CleanRedisJob> _logger;
        private readonly IServiceProvider _provider;

        public CleanRedisJob(
            ILogger<CleanRedisJob> logger,
            IServiceProvider provider)
        {
            _logger = logger;
            _provider = provider;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("CleanRedisJob started at {Time}", DateTime.Now);

            try
            {
                using var scope = _provider.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var redis = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>();
                var database = redis.GetDatabase();

                // 1. Cleanup completed topics
                await CleanupCompletedTopicsAsync(unitOfWork, database);

                // 2. Cleanup orphaned Redis keys
                await CleanupOrphanedRedisKeysAsync(redis);

                // 3. Cleanup expired topic run keys
                await CleanupExpiredRunKeysAsync(unitOfWork, database);

                _logger.LogInformation("CleanRedisJob completed successfully at {Time}", DateTime.Now);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in CleanRedisJob");
                throw; // Re-throw để Quartz biết job failed
            }
        }

        /// <summary>
        /// Cleanup Redis keys cho các topic đã hoàn thành
        /// </summary>
        private async Task CleanupCompletedTopicsAsync(IUnitOfWork unitOfWork, IDatabase database)
        {
            try
            {
                // Lấy danh sách topic đã hoàn thành trong 24h qua
                var completedTopics = unitOfWork.Topic.FindAll(x =>
                    x.Status == StatusCrawling.Completed &&
                    x.UpdatedDate >= DateTime.Now.AddDays(-1))
                    .Select(x => x.Id)
                    .ToList();

                if (!completedTopics.Any())
                {
                    _logger.LogInformation("No completed topics found for cleanup");
                    return;
                }

                var platforms = new[] { "Tiktok", "Youtube", "Google", "GoogleAI", "Apify", "Facebook" };
                var deletedKeysCount = 0;

                foreach (var topicId in completedTopics)
                {
                    var keysToDelete = new List<string>();

                    // Platform quota keys
                    foreach (var platform in platforms)
                    {
                        keysToDelete.Add($"total_request_{platform}Limit");
                        keysToDelete.Add($"total_request_Used{platform}");
                        keysToDelete.Add($"total_request_Used{platform}_Topic_{topicId}");
                    }

                    // Run key
                    keysToDelete.Add($"run_topic_{topicId}");

                    // Các keys khác liên quan đến topic (nếu có)
                    keysToDelete.Add($"crawl_status_{topicId}");
                    keysToDelete.Add($"crawl_progress_{topicId}");

                    // Xóa keys
                    foreach (var key in keysToDelete)
                    {
                        if (await database.KeyExistsAsync(key))
                        {
                            await database.KeyDeleteAsync(key);
                            deletedKeysCount++;
                        }
                    }
                }

                _logger.LogInformation("Cleaned up {KeysCount} Redis keys for {TopicsCount} completed topics",
                    deletedKeysCount, completedTopics.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up completed topics Redis keys");
            }
        }

        /// <summary>
        /// Cleanup các Redis keys orphaned (không có topic tương ứng)
        /// </summary>
        private async Task CleanupOrphanedRedisKeysAsync(IConnectionMultiplexer redis)
        {
            try
            {
                var database = redis.GetDatabase();
                var server = redis.GetServers().FirstOrDefault();

                if (server == null)
                {
                    _logger.LogWarning("No Redis server found for orphaned keys cleanup");
                    return;
                }

                var patterns = new[]
                {
                    "total_request_*Limit",
                    "total_request_Used*",
                    "run_topic_*",
                    "crawl_status_*",
                    "crawl_progress_*"
                };

                var totalDeletedKeys = 0;

                foreach (var pattern in patterns)
                {
                    try
                    {
                        var keys = server.Keys(pattern: pattern, pageSize: 1000).ToArray();

                        if (keys.Length > 0)
                        {
                            // Xóa theo batch để tránh timeout
                            var batchSize = 100;
                            for (int i = 0; i < keys.Length; i += batchSize)
                            {
                                var batch = keys.Skip(i).Take(batchSize).ToArray();
                                var deletedCount = await database.KeyDeleteAsync(batch);
                                totalDeletedKeys += (int)deletedCount;
                            }
                        }

                        _logger.LogInformation("Pattern {Pattern}: Deleted {Count} keys", pattern, keys.Length);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error cleaning pattern {Pattern}", pattern);
                    }
                }

                _logger.LogInformation("Total orphaned keys deleted: {Count}", totalDeletedKeys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up orphaned Redis keys");
            }
        }

        /// <summary>
        /// Cleanup các run keys của topic đã quá thời gian không hoạt động
        /// </summary>
        private async Task CleanupExpiredRunKeysAsync(IUnitOfWork unitOfWork, IDatabase database)
        {
            try
            {
                // Lấy danh sách topic đã không crawl trong 2 giờ qua
                var expiredTopics = unitOfWork.Topic.FindAll(x =>
                    x.Status != StatusCrawling.Completed &&
                    x.UpdatedDate < DateTime.Now.AddHours(-2))
                    .Select(x => x.Id)
                    .ToList();

                if (!expiredTopics.Any())
                {
                    _logger.LogInformation("No expired topics found for run key cleanup");
                    return;
                }

                var deletedCount = 0;
                foreach (var topicId in expiredTopics)
                {
                    var runKey = $"run_topic_{topicId}";
                    if (await database.KeyExistsAsync(runKey))
                    {
                        await database.KeyDeleteAsync(runKey);
                        deletedCount++;
                    }
                }

                _logger.LogInformation("Cleaned up {Count} expired run keys", deletedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired run keys");
            }
        }
    }
}