using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Handler.CrawlerTiktok;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.RequestTiktok;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.Services.Implementation.Notifications;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Data.Core;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System.Linq.Expressions;
using System.Net;
using System.Security.Claims;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.ViewModel.Posts;
using AutoMapper;
using SLMS.Crawler.Tests.Helper;

namespace SLMS.Crawler.Tests.Handler.CrawlerTiktok
{
    [TestFixture]
    public class GetTiktokUserVideoHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<TiktokApiSettings>> _tiktokApiSettingsMock;
        private Mock<IOptions<GeminiApiSettings>> _geminiApiSettingsMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _databaseMock;
        private Mock<ILogger<GetTiktokUserVideoHandler>> _loggerMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;
        private Mock<IServiceProvider> _serviceProviderMock;

        // Create concrete instances for helper classes since we can't easily mock them
        private CrawlingStatusHelper _crawlingStatusHelper;
        private SendNotification _sendNotification;
        private CalculateRequestTiktok _calculateRequestTiktok;

        private GetTiktokUserVideoHandler _handler;

        private Guid _testTopicId;
        private Guid _testObjectId;
        private Guid _testUserId;

        [SetUp]
        public void SetUp()
        {
            // 🟦 1. Init test identifiers
            _testTopicId = Guid.NewGuid();
            _testObjectId = Guid.NewGuid();
            _testUserId = Guid.NewGuid();

            // 🟦 2. Init mocks
            InitMocks();

            // 🟦 3. Setup configurations, DI, Redis
            SetupConfigurations();
            SetupRedis();
            SetupServiceScope();

            // 🟦 4. Create helper class instances
            CreateHelperInstances();

            // 🟦 5. Init handler under test
            _handler = new GetTiktokUserVideoHandler(
                _unitOfWorkMock.Object,
                _httpClient,
                _apiKeyApiSettingsMock.Object,
                _tiktokApiSettingsMock.Object,
                _mapperMock.Object,
                _geminiApiSettingsMock.Object,
                _redisMock.Object,
                _loggerMock.Object,
                _kafkaProducerServiceMock.Object,
                _kafkaOptionsMock.Object,
                _crawlingStatusHelper,
                _calculateRequestTiktok,
                _sendNotification
            );
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient?.Dispose();
        }

        [Test]
        public async Task Handle_ShouldReturnStoppedMessage_WhenTopicIsStopped()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            SetupRedisRunTopic(_testTopicId, RedisValue.Null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("200"));
                Assert.That(result.Message, Is.EqualTo("Topic đã được dừng"));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenGeminiApiKeyIsExceeded()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();
            SetupBasicMocks(topic, testObject, keywords);
            SetupGeminiApiKeyExceeded();
            SetupRedisRunTopic(_testTopicId, "1");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("429"));
                Assert.That(result.Message, Is.EqualTo("Gemini API đã hết hạn. Dừng toàn bộ quá trình thu thập."));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenTiktokApiKeyIsExceeded()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();
            SetupBasicMocks(topic, testObject, keywords);
            SetupValidGeminiApiKey();
            SetupTiktokApiKeyExceeded();
            SetupRedisRunTopic(_testTopicId, "1");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("429"));
                Assert.That(result.Message, Is.EqualTo("Tiktok API đã hết hạn. Dừng toàn bộ quá trình thu thập."));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenObjectNotFound()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var keywords = CreateTestKeywords();
            SetupBasicMocks(topic, null, keywords);
            SetupValidGeminiApiKey();
            SetupValidTiktokApiKey();
            SetupRedisRunTopic(_testTopicId, "1");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("404"));
                Assert.That(result.Message, Is.EqualTo("Object not found."));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnSuccess_WhenCrawlingUserVideosSuccessfully()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId,
                PublishDateAfter = DateTime.UtcNow.AddDays(-7),
                MaxPostPerObject = "10"
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, testObject, keywords);
            SetupValidApiKeys();
            SetupRedisRunTopic(_testTopicId, "1");

            // Mock TikTok API responses
            SetupSuccessfulTiktokUserResponses();

            // Mock post insertion
            var mockPosts = new List<Posts>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.FindAll(It.IsAny<Expression<Func<Posts, bool>>>()))
                          .Returns(mockPosts);

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldHandleGeneralException_WhenUnexpectedErrorOccurs()
        {
            // Arrange
            var command = new GetUserVideosCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            // Mock để throw exception ngay từ đầu
            _unitOfWorkMock
                .Setup(u => u.Topic.GetById(_testTopicId, null))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Mock Redis để tránh null reference
            SetupRedisRunTopic(_testTopicId, "1");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
                Assert.That(result.Message, Does.Contain("Có lỗi đã xảy ra khi thu thập dữ liệu bằng TikTok."));
            });
        }

        #region Helper Methods

        private void SetupConfigurations()
        {
            _tiktokApiSettingsMock.Setup(x => x.Value).Returns(new TiktokApiSettings
            {
                Host = "tiktok-api23.p.rapidapi.com",
                HostForSearch = "tiktok-api23.p.rapidapi.com",
                Key = "test-tiktok-key"
            });

            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings
            {
                Key = "test-key",
                IV = "test-iv"
            });

            _geminiApiSettingsMock.Setup(x => x.Value).Returns(new GeminiApiSettings
            {
                BaseUrl = "https://api.gemini.com",
                ModelName = "gemini-pro"
            });

            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                CommentCrawl = "comment-topic",
                SentimentPostTriggerYoutube = "sentiment-topic"
            });
        }

        private void SetupRedis()
        {
            _redisMock.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>())).Returns(_databaseMock.Object);
        }

        private void SetupServiceScope()
        {
            // Create a concrete service provider that returns our mocked services
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(_unitOfWorkMock.Object);
            serviceCollection.AddSingleton(_kafkaProducerServiceMock.Object);
            serviceCollection.AddSingleton(_redisMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            _serviceScopeMock.Setup(x => x.ServiceProvider).Returns(serviceProvider);
            _scopeFactoryMock.Setup(x => x.CreateScope()).Returns(_serviceScopeMock.Object);
        }

        private void CreateHelperInstances()
        {
            // Create mock for IHubContext<NotificationHub>
            var hubContextMock = new Mock<IHubContext<NotificationHub>>();

            // Create concrete instances with mocked dependencies
            _calculateRequestTiktok = new CalculateRequestTiktok(
                _redisMock.Object,
                new Mock<ILogger<CalculateRequestTiktok>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object
            );

            _sendNotification = new SendNotification(
                new Mock<ILogger<SendNotification>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object
            );

            _crawlingStatusHelper = new CrawlingStatusHelper(
                _redisMock.Object,
                hubContextMock.Object,
                new Mock<ILogger<CrawlingStatusHelper>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object,
                _sendNotification
            );
        }

        private Topics CreateTestTopic()
        {
            return new Topics
            {
                Id = _testTopicId,
                UserId = _testUserId,
                Status = StatusCrawling.Pending,
                Name = "Test Topic"
            };
        }

        private Objects CreateTestObject()
        {
            return new Objects
            {
                Id = _testObjectId,
                Url = "https://www.tiktok.com/@testuser",
                Name = "Test User"
            };
        }

        private List<TopicKeyWords> CreateTestKeywords()
        {
            return new List<TopicKeyWords>
            {
                new TopicKeyWords { TopicId = _testTopicId, Keywords = "test", IsActive = true },
                new TopicKeyWords { TopicId = _testTopicId, Keywords = "sample", IsActive = true }
            };
        }

        private void SetupBasicMocks(Topics topic, Objects testObject, List<TopicKeyWords> keywords)
        {
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null)).ReturnsAsync(topic);
            if (testObject != null)
            {
                _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId, null)).ReturnsAsync(testObject);
            }

            // Setup keywords
            var keywordsMock = keywords.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.TopicKeyWord.FindAll(It.IsAny<Expression<Func<TopicKeyWords, bool>>>()))
                          .Returns(keywordsMock);

            // Setup CommitAsync
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        }

        private void SetupValidGeminiApiKey()
        {
            var geminiApiKey = new ApiKeys
            {
                Note = "Gemini",
                ApiKey = "valid-gemini-key",
                Status = ApikeyStatus.OK,
                ExpiresAt = DateTime.Now.AddDays(1)
            };

            var geminiApiKeys = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(geminiApiKeys);
        }

        private void SetupGeminiApiKeyExceeded()
        {
            var geminiApiKey = new ApiKeys
            {
                Note = "Gemini",
                ApiKey = "expired-gemini-key",
                Status = ApikeyStatus.Exceeded
            };

            var geminiApiKeys = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(geminiApiKeys);
        }

        private void SetupValidTiktokApiKey()
        {
            var tiktokApiKey = new ApiKeys
            {
                Note = "Tiktok scraper",
                ApiKey = "valid-tiktok-key",
                Status = ApikeyStatus.OK,
                ExpiresAt = DateTime.Now.AddDays(1)
            };

            var apiKeys = new List<ApiKeys> { tiktokApiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupValidApiKeys()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "Tiktok scraper", ApiKey = "valid-tiktok-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupTiktokApiKeyExceeded()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "Tiktok scraper", ApiKey = "expired-tiktok-key", Status = ApikeyStatus.Exceeded }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupSuccessfulTiktokUserResponses()
        {
            var userInfoResponse = @"{
                ""data"": {
                    ""user"": {
                        ""uniqueId"": ""testuser"",
                        ""nickname"": ""Test User"",
                        ""avatarThumb"": ""https://example.com/avatar.jpg"",
                        ""followerCount"": 1000,
                        ""followingCount"": 100,
                        ""heartCount"": 5000,
                        ""videoCount"": 50
                    }
                }
            }";

            var userVideosResponse = @"{
                ""data"": [
                    {
                        ""id"": ""test-video-1"",
                        ""desc"": ""Test TikTok video from user"",
                        ""video"": {
                            ""playAddr"": ""https://example.com/video1.mp4"",
                            ""cover"": ""https://example.com/cover1.jpg""
                        },
                        ""author"": {
                            ""uniqueId"": ""testuser"",
                            ""nickname"": ""Test User""
                        },
                        ""stats"": {
                            ""playCount"": 1000,
                            ""diggCount"": 50,
                            ""commentCount"": 10
                        },
                        ""createTime"": 1640995200
                    }
                ],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(userInfoResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(userVideosResponse)
                });
        }

        private void InitMocks()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _tiktokApiSettingsMock = new Mock<IOptions<TiktokApiSettings>>();
            _geminiApiSettingsMock = new Mock<IOptions<GeminiApiSettings>>();
            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _loggerMock = new Mock<ILogger<GetTiktokUserVideoHandler>>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
            _serviceProviderMock = new Mock<IServiceProvider>();
        }

        private void SetupRedisRunTopic(Guid topicId, RedisValue value)
        {
            _databaseMock.Setup(x =>
                x.StringGetAsync($"run_topic_{topicId}", It.IsAny<CommandFlags>()))
                .ReturnsAsync(value);
        }

        #endregion
    }
}
