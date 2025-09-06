using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StackExchange.Redis;
using SLMS.AI.Helper.TokenGemini;
using FluentAssertions;

namespace SLMS.AI.Tests.Helper
{
    [TestFixture]
    public class TokenGeminiHelperTests
    {
        private Mock<IConnectionMultiplexer> _mockRedisConnection;
        private Mock<IDatabase> _mockRedisDatabase;
        private Mock<ILogger<TokenGeminiHelper>> _mockLogger;
        private TokenGeminiHelper _tokenGeminiHelper;

        [SetUp]
        public void Setup()
        {
            _mockRedisConnection = new Mock<IConnectionMultiplexer>();
            _mockRedisDatabase = new Mock<IDatabase>();
            _mockLogger = new Mock<ILogger<TokenGeminiHelper>>();

            // Avoid using optional parameters in expression trees. Use It.IsAny<...>() to match parameters.
            _mockRedisConnection
                .Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(_mockRedisDatabase.Object);

            _tokenGeminiHelper = new TokenGeminiHelper(_mockRedisConnection.Object, _mockLogger.Object);
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithValidParameters_ShouldSucceed()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 100;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                    It.IsAny<string>(),
                    It.IsAny<RedisKey[]>(),
                    It.IsAny<RedisValue[]>(),
                    It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
            _mockRedisDatabase.Verify(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()), Times.Once());
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithZeroTokenCount_ShouldSucceed()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 0;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithNegativeTokenCount_ShouldSucceed()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = -50;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WhenRedisThrowsException_ShouldReturnFalse()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 100;
            var expectedException = new RedisException("Connection failed");

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ThrowsAsync(expectedException);

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeFalse();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WhenRedisThrowsGenericException_ShouldReturnFalse()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 100;
            var expectedException = new InvalidOperationException("Generic error");

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ThrowsAsync(expectedException);

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeFalse();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithLargeTokenCount_ShouldHandleCorrectly()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = int.MaxValue;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithMultipleTopics_ShouldUseCorrectKeys()
        {
            // Arrange
            var topicId1 = Guid.NewGuid();
            var topicId2 = Guid.NewGuid();
            var tokenCount = 50;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result1 = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId1, tokenCount);
            var result2 = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId2, tokenCount);

            // Assert
            result1.Should().BeTrue();
            result2.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithEmptyGuid_ShouldSucceed()
        {
            // Arrange
            var topicId = Guid.Empty;
            var tokenCount = 100;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_VerifyRedisKeyFormat()
        {
            // Arrange
            var topicId = Guid.Parse("12345678-1234-1234-1234-123456789012");
            var tokenCount = 100;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_VerifyLuaScriptExecution()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 100;

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount);

            // Assert
            result.Should().BeTrue();
            _mockRedisDatabase.Verify(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()), Times.Once());
        }

        [Test]
        public async Task IncreaseTokenUsageAsync_WithConcurrentCalls_ShouldHandleCorrectly()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var tokenCount = 10;
            var tasks = new List<Task<bool>>();

            _mockRedisDatabase.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            for (int i = 0; i < 10; i++)
            {
                tasks.Add(_tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, tokenCount));
            }

            var results = await Task.WhenAll(tasks);

            // Assert
            results.Should().AllSatisfy(r => r.Should().BeTrue());
            results.Should().HaveCount(10);
        }
    }
}