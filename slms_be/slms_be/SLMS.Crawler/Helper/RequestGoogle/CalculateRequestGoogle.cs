
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Crawler.ViewModel.Kafka;
using StackExchange.Redis;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Helper.RequestGoogle
{
    public class CalculateRequestGoogle
    {
        private readonly StackExchange.Redis.IDatabase _redis;
        private readonly ILogger<CalculateRequestGoogle> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly KafkaSettingsViewModel _kafka;

        public CalculateRequestGoogle(
            IConnectionMultiplexer redis,
            ILogger<CalculateRequestGoogle> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<KafkaSettingsViewModel> kafkaOptions)
        {
            _redis = redis.GetDatabase();
            _logger = logger;
            _scopeFactory = scopeFactory;
            _kafka = kafkaOptions.Value;
        }
        public async Task<bool> IncreaseTopicGoogleRapidRequest(Guid topicId, int value)
        {
            string redisKeyRequestTotal = $"total_request_GoogleLimit";
            string redisKeyRequestUsed = $"total_request_UsedGoogle";
            string redisKeyRequestUsed_Topic = $"total_request_UsedGoogle_Topic_{topicId}";

            if (_redis == null)
                return false;

            try
            {
                string luaScript = @"
local total = tonumber(redis.call('GET', KEYS[1]) or '0')
local used = tonumber(redis.call('GET', KEYS[2]) or '0')
local increment = tonumber(ARGV[1])

if used + increment <= total then
    redis.call('INCRBY', KEYS[2], increment)
    redis.call('INCRBY', KEYS[3], increment)
    return 1
else
    return 0
end
";

                var result = await _redis.ScriptEvaluateAsync(
                    luaScript,
                    new RedisKey[]
                    {
                redisKeyRequestTotal,        // KEYS[1]
                redisKeyRequestUsed,         // KEYS[2]
                redisKeyRequestUsed_Topic    // KEYS[3]
                    },
                    new RedisValue[]
                    {
                value                        // ARGV[1]
                    }
                );

                if ((int)result == 1)
                {
                    _logger.LogInformation("Increased request for topic {TopicId} by {Value}", topicId, value);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Cannot increase request for topic {TopicId}: total quota exceeded", topicId);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while increasing request for topic {TopicId}", topicId);
                return false;
            }
        }

            public async Task<bool> IncreaseTopicGoogleApifyRequest(Guid topicId, int value)
            {
                string redisKeyRequestTotal = $"total_request_ApifyLimit";
                string redisKeyRequestUsed = $"total_request_UsedApify";
                string redisKeyRequestUsed_Topic = $"total_request_UsedApify_Topic_{topicId}";

                if (_redis == null)
                    return false;

                try
                {
                    string luaScript = @"
local total = tonumber(redis.call('GET', KEYS[1]) or '0')
local used = tonumber(redis.call('GET', KEYS[2]) or '0')
local increment = tonumber(ARGV[1])

if used + increment <= total then
    redis.call('INCRBY', KEYS[2], increment)
    redis.call('INCRBY', KEYS[3], increment)
    return 1
else
    return 0
end
";

                    var result = await _redis.ScriptEvaluateAsync(
                        luaScript,
                        new RedisKey[]
                        {
                redisKeyRequestTotal,        // KEYS[1]
                redisKeyRequestUsed,         // KEYS[2]
                redisKeyRequestUsed_Topic    // KEYS[3]
                        },
                        new RedisValue[]
                        {
                value                        // ARGV[1]
                        }
                    );

                    if ((int)result == 1)
                    {
                        _logger.LogInformation("Increased request for topic {TopicId} by {Value}", topicId, value);
                        return true;
                    }
                    else
                    {
                        _logger.LogWarning("Cannot increase request for topic {TopicId}: total quota exceeded", topicId);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while increasing request for topic {TopicId}", topicId);
                    return false;
                }
            }
        }
}


