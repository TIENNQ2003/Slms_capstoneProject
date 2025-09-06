using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Threading.Tasks;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using System.Collections.Concurrent;

namespace SLMS.Crawler.Helper.Quota
{
    public class ApiKeyUsageHelper : IDisposable
    {
        private readonly IDatabase _redis;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ApiKeyUsageHelper> _logger;
        private readonly Timer _batchCommitTimer;

        private const int MAX_RETRY_COUNT = 3;
        private const int BATCH_COMMIT_INTERVAL_MINUTES = 5;
        private const int REDIS_KEY_EXPIRY_HOURS = 24;

        // Tracks pending commits with both API key ID and endpoint
        private readonly ConcurrentDictionary<(Guid ApiKeyId, string Endpoint), int> _pendingCommits = new();

        public ApiKeyUsageHelper(
            IConnectionMultiplexer redis,
            IServiceScopeFactory scopeFactory,
            ILogger<ApiKeyUsageHelper> logger)
        {
            _redis = redis.GetDatabase();
            _scopeFactory = scopeFactory;
            _logger = logger;

            // Initialize batch commit timer
            _batchCommitTimer = new Timer(
                async _ => await BatchCommitUsageAsync(),
                null,
                TimeSpan.FromMinutes(BATCH_COMMIT_INTERVAL_MINUTES),
                TimeSpan.FromMinutes(BATCH_COMMIT_INTERVAL_MINUTES));
        }

        public async Task<bool> CheckRedisHealthAsync()
        {
            try
            {
                var pingResult = await _redis.PingAsync();
                return pingResult != TimeSpan.Zero;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis health check failed");
                return false;
            }
        }

        public async Task IncreaseRedisUsageAsync(Guid apiKeyId, string endpoint, int usedUnit)
        {
            if (usedUnit <= 0) return;
            if (string.IsNullOrWhiteSpace(endpoint))
                throw new ArgumentException("Endpoint cannot be null or empty", nameof(endpoint));

            string redisKey = GetRedisKey(apiKeyId, endpoint);

            for (int retry = 0; retry < MAX_RETRY_COUNT; retry++)
            {
                try
                {
                    await _redis.StringIncrementAsync(redisKey, usedUnit);
                    await _redis.KeyExpireAsync(redisKey, TimeSpan.FromHours(REDIS_KEY_EXPIRY_HOURS));

                    // Track pending commit with endpoint
                    _pendingCommits.AddOrUpdate(
                        (apiKeyId, endpoint),
                        usedUnit,
                        (_, existing) => existing + usedUnit);

                    _logger.LogDebug("Increased {UsedUnit} units for {Endpoint} (API Key {ApiKeyId})",
                        usedUnit, endpoint, apiKeyId);
                    return;
                }
                catch (Exception ex) when (retry < MAX_RETRY_COUNT - 1)
                {
                    _logger.LogWarning(ex,
                        "Failed to increase usage for {Endpoint} (Attempt {Retry}/{MaxRetries})",
                        endpoint, retry + 1, MAX_RETRY_COUNT);
                    await Task.Delay(100 * (retry + 1));
                }
            }

            throw new InvalidOperationException(
                $"Failed to increase usage after {MAX_RETRY_COUNT} attempts for endpoint {endpoint}");
        }

        public async Task CommitUsageAsync(Guid apiKeyId, bool forceCommit = false)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                // Get all endpoints with pending commits for this API key
                var endpointsToCommit = _pendingCommits
                    .Where(x => x.Key.ApiKeyId == apiKeyId)
                    .ToList();

                if (!endpointsToCommit.Any() && !forceCommit)
                {
                    _logger.LogDebug("No usage to commit for API Key {ApiKeyId}", apiKeyId);
                    return;
                }

                var apiKey = await unitOfWork.ApiKey
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.Id == apiKeyId);

                if (apiKey == null)
                {
                    throw new InvalidOperationException($"API Key {apiKeyId} not found");
                }

                int totalUsed = 0;

                foreach (var ((_, endpoint), usedUnit) in endpointsToCommit)
                {
                    // Create usage record for each endpoint
                    var usage = new ApiKeyUsages
                    {
                        ApiKeyId = apiKeyId,
                        Endpoint = endpoint,
                        UsedUnit = usedUnit,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };
                    unitOfWork.ApiKeyUsage.Insert(usage);

                    totalUsed += usedUnit;

                    _logger.LogInformation("Committed {UsedUnit} units for {Endpoint} (API Key {ApiKeyId})",
                        usedUnit, endpoint, apiKeyId);
                }

                // Update API key quota
                apiKey.QuotaUsed += totalUsed;
                apiKey.LastCheckedAt = DateTime.UtcNow;
                apiKey.UpdatedDate = DateTime.UtcNow;
                unitOfWork.ApiKey.Update(apiKey);

                await unitOfWork.CommitAsync();

                // Clean up committed entries
                foreach (var key in endpointsToCommit.Select(x => x.Key))
                {
                    _pendingCommits.TryRemove(key, out _);
                    await _redis.KeyDeleteAsync(GetRedisKey(key.ApiKeyId, key.Endpoint));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error committing usage for API Key {ApiKeyId}", apiKeyId);
                throw;
            }
        }

        private async Task BatchCommitUsageAsync()
        {
            _logger.LogInformation("Starting batch commit of API key usages");

            try
            {
                // Get all unique API keys with pending commits
                var apiKeysToCommit = _pendingCommits
                    .Select(x => x.Key.ApiKeyId)
                    .Distinct()
                    .ToList();

                foreach (var apiKeyId in apiKeysToCommit)
                {
                    try
                    {
                        await CommitUsageAsync(apiKeyId, forceCommit: true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Failed to batch commit usage for API Key {ApiKeyId}",
                            apiKeyId);
                        // Continue with next API key
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in batch commit process");
            }
        }

        private static string GetRedisKey(Guid apiKeyId, string endpoint)
            => $"api_key_usage:{apiKeyId}:{endpoint.SanitizeForRedisKey()}";

        public void Dispose()
        {
            _batchCommitTimer?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    public static class StringExtensions
    {
        public static string SanitizeForRedisKey(this string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return new string(input
                .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == ':')
                .ToArray());
        }
    }
}
