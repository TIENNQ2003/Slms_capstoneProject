using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Threading.Tasks;

namespace SLMS.AI.Helper.TokenGemini
{
    public class TokenGeminiHelper
    {
        private readonly IDatabase _redis;
        private readonly ILogger<TokenGeminiHelper> _logger;

        public TokenGeminiHelper(IConnectionMultiplexer redis, ILogger<TokenGeminiHelper> logger)
        {
            _redis = redis.GetDatabase();
            _logger = logger;
        }

        public async Task<bool> IncreaseTokenUsageAsync(Guid topicId, int tokenCount)
        {
            string redisKey = $"total_request_UsedGoogleAI_Topic_{topicId}";

            const string luaScript = @"
redis.call('INCRBY', KEYS[1], ARGV[1])
return 1
";

            try
            {
                await _redis.ScriptEvaluateAsync(
                    luaScript,
                    new RedisKey[] { redisKey },
                    new RedisValue[] { tokenCount }
                );

                _logger.LogInformation("✅ Token increased for topic {TopicId} by {TokenCount}", topicId, tokenCount);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to increase token for topic {TopicId}", topicId);
                return false;
            }
        }
    }
}
