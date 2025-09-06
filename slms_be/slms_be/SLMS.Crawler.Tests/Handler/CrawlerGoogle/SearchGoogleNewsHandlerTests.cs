using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.Command.CrawlerGoogle;
using SLMS.Crawler.Handler.CrawlerGoogle;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.RequestGoogle;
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
using AutoMapper;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Crawler.Tests.Helper;
using SLMS.Crawler.ViewModel.CrawlerGoogle;

namespace SLMS.Crawler.Tests.Handler.CrawlerGoogle
{
    [TestFixture]
    public class SearchGoogleNewsHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private Mock<ILogger<SearchGoogleNewsHandler>> _loggerMock;
        private Mock<IOptions<GoogleApiSettings>> _googleApiSettingsMock;
        private Mock<IOptions<GoogleRapidApiSettings>> _rapidApiSettingsMock;
        private Mock<IHttpClientFactory> _httpClientFactoryMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private Mock<IOptions<ApifySettings>> _apifyOptionsMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _databaseMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;
        private Mock<IServiceProvider> _serviceProviderMock;

        // Create concrete instances for helper classes since we can't easily mock them
        private CrawlingStatusHelper _crawlingStatusHelper;
        private SendNotification _sendNotification;
        private CalculateRequestGoogle _calculateRequestGoogle;
        private ApiKeyUsageHelper _apiKeyUsageHelper;

        private SearchGoogleNewsHandler _handler;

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
            _handler = new SearchGoogleNewsHandler(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _loggerMock.Object,
                _googleApiSettingsMock.Object,
                _rapidApiSettingsMock.Object,
                _httpClientFactoryMock.Object,
                _kafkaProducerServiceMock.Object,
                _kafkaOptionsMock.Object,
                _apifyOptionsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _redisMock.Object,
                _crawlingStatusHelper,
                _apiKeyUsageHelper,
                _calculateRequestGoogle,
                _sendNotification
            );
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient?.Dispose();
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenTopicNotFound()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null))
                          .ReturnsAsync((Topics)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.False);
                Assert.That(result.Message, Is.EqualTo("Topic not found."));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenGeminiApiKeyIsExceeded()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, keywords);
            SetupGeminiApiKeyExceeded();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.False);
                Assert.That(result.Message, Does.Contain("Gemini API đã hết hạn"));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenGoogleNewsApiKeyIsExceeded()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, keywords);
            SetupValidGeminiApiKey();
            SetupGoogleNewsApiKeyExceeded();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.False);
                Assert.That(result.Message, Does.Contain("Google News API đã hết hạn"));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenApifyApiKeyIsExceeded()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, keywords);
            SetupValidGeminiApiKey();
            SetupValidGoogleNewsApiKey();
            SetupApifyApiKeyExceeded();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.False);
                Assert.That(result.Message, Does.Contain("Apify API đã hết hạn"));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnSuccess_WhenCrawlingNewsSuccessfully()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId,
                PublishedDateAfter = DateTime.UtcNow.AddDays(-7),
                MaxPostPerObject = "10"
            };

            var topic = CreateTestTopic();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, keywords);
            SetupValidApiKeys();
            SetupSuccessfulRapidApiResponses();
            SetupSuccessfulApifyResponses();

            // Mock post insertion
            var mockPosts = new List<Posts>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Post.FindAll(It.IsAny<Expression<Func<Posts, bool>>>()))
                          .Returns(mockPosts);

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
        }

        [Test]
        public async Task Handle_ShouldHandleGeneralException_WhenUnexpectedErrorOccurs()
        {
            // Arrange
            var query = new SearchGoogleNewsQuery
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            // Mock để throw exception ngay từ đầu
            _unitOfWorkMock
                .Setup(u => u.Topic.GetById(_testTopicId, null))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.False);
                Assert.That(result.Message, Does.Contain("Có lỗi đã xảy ra khi thu thập dữ liệu bằng Google News."));
            });
        }

        #region Helper Methods

        private void SetupConfigurations()
        {
            _googleApiSettingsMock.Setup(x => x.Value).Returns(new GoogleApiSettings
            {
                ApiKey = "test-google-api-key"
            });

            _rapidApiSettingsMock.Setup(x => x.Value).Returns(new GoogleRapidApiSettings
            {
                RapidAPIKey = "test-rapid-api-key"
            });

            _apifyOptionsMock.Setup(x => x.Value).Returns(new ApifySettings
            {
                Token = "test-apify-token",
                ActorId = "test-actor-id"
            });

            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                CommentCrawl = "comment-topic",
                SentimentPostTriggerYoutube = "sentiment-topic"
            });

            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings
            {
                Key = "test-key",
                IV = "test-iv"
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
            _calculateRequestGoogle = new CalculateRequestGoogle(
                _redisMock.Object,
                new Mock<ILogger<CalculateRequestGoogle>>().Object,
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

            _apiKeyUsageHelper = new ApiKeyUsageHelper(
                _redisMock.Object,
                _scopeFactoryMock.Object,
                new Mock<ILogger<ApiKeyUsageHelper>>().Object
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

        private List<TopicKeyWords> CreateTestKeywords()
        {
            return new List<TopicKeyWords>
            {
                new TopicKeyWords { TopicId = _testTopicId, Keywords = "test", IsActive = true },
                new TopicKeyWords { TopicId = _testTopicId, Keywords = "sample", IsActive = true }
            };
        }

        private void SetupBasicMocks(Topics topic, List<TopicKeyWords> keywords)
        {
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null)).ReturnsAsync(topic);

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

            var geminiApiKeys = new List<ApiKeys> { geminiApiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(geminiApiKeys);
        }

        private void SetupGeminiApiKeyExceeded()
        {
            var geminiApiKey = new ApiKeys
            {
                Note = "Gemini",
                ApiKey = "expired-gemini-key",
                Status = ApikeyStatus.Exceeded
            };

            var geminiApiKeys = new List<ApiKeys> { geminiApiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(geminiApiKeys);
        }

        private void SetupValidGoogleNewsApiKey()
        {
            var googleNewsApiKey = new ApiKeys
            {
                Note = "News scraper",
                ApiKey = "valid-google-news-key",
                Status = ApikeyStatus.OK,
                ExpiresAt = DateTime.Now.AddDays(1)
            };

            var apiKeys = new List<ApiKeys> { googleNewsApiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(apiKeys);
        }

        private void SetupGoogleNewsApiKeyExceeded()
        {
            var googleNewsApiKey = new ApiKeys
            {
                Note = "News scraper",
                ApiKey = "expired-google-news-key",
                Status = ApikeyStatus.Exceeded
            };

            var apiKeys = new List<ApiKeys> { googleNewsApiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(apiKeys);
        }

        private void SetupValidApiKeys()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "News scraper", ApiKey = "valid-google-news-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "Apify crawl", ApiKey = "valid-apify-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) }
            }.BuildAsyncMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(apiKeys);
        }

        private void SetupApifyApiKeyExceeded()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "News scraper", ApiKey = "valid-google-news-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Note = "Apify crawl", ApiKey = "expired-apify-key", Status = ApikeyStatus.Exceeded }
            }.BuildAsyncMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.FindAll(It.IsAny<Expression<Func<ApiKeys, bool>>>()))
                          .Returns(apiKeys);
        }

        private void SetupSuccessfulRapidApiResponses()
        {
            var newsResponse = @"{
                ""data"": [
                    {
                        ""title"": ""Test News Article"",
                        ""link"": ""https://example.com/news1"",
                        ""published"": ""2023-01-01T00:00:00Z"",
                        ""source"": ""Test Source"",
                        ""snippet"": ""This is a test news article with test keyword""
                    }
                ]
            }";

            var mockHttpClient = new Mock<HttpClient>();
            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(_httpClient);

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(newsResponse)
                });
        }

        private void SetupSuccessfulApifyResponses()
        {
            var apifyResponse = @"{
                ""data"": [
                    {
                        ""url"": ""https://example.com/news1"",
                        ""content"": ""This is the full content of the news article extracted by Apify.""
                    }
                ]
            }";

            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(apifyResponse)
                });
        }

        private void InitMocks()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<SearchGoogleNewsHandler>>();
            _googleApiSettingsMock = new Mock<IOptions<GoogleApiSettings>>();
            _rapidApiSettingsMock = new Mock<IOptions<GoogleRapidApiSettings>>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            _apifyOptionsMock = new Mock<IOptions<ApifySettings>>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
            _serviceProviderMock = new Mock<IServiceProvider>();

            // Setup HttpClientFactory to return our mocked HttpClient
            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(_httpClient);
        }

        #endregion
    }
}
