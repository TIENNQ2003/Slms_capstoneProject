using Microsoft.AspNetCore.Http;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using NUnit.Framework;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.Command.CrawlerGoogle;
using SLMS.Crawler.Handler.CrawlerGoogle;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.Helper.RequestGoogle;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.CrawlerGoogle;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Data.Core;
using SLMS.Crawler.Services.Implementation.Notifications;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System.Net;
using System.Security.Claims;
using System.Text;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;

namespace SLMS.Crawler.Tests.Google {
    [TestFixture]
    public class SearchGoogleNewsHandlerTests {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private Mock<ILogger<SearchGoogleNewsHandler>> _loggerMock;
        private Mock<IHttpClientFactory> _httpClientFactoryMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _databaseMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;
        private Mock<IOptions<GoogleApiSettings>> _googleApiOptionsMock;
        private Mock<IOptions<GoogleRapidApiSettings>> _rapidApiOptionsMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<IOptions<ApifySettings>> _apifyOptionsMock;

        private CalculateRequestGoogle _calculateRequestGoogle;
        private CrawlingStatusHelper _crawlingStatusHelper;
        private ApiKeyUsageHelper _apiKeyUsageHelper;
        private SendNotification _sendNotification;

        private Guid _testTopicId;
        private Guid _testUserId;
        private Guid _testObjectId;

        [SetUp]
        public void SetUp() {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<SearchGoogleNewsHandler>>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
            _googleApiOptionsMock = new Mock<IOptions<GoogleApiSettings>>();
            _rapidApiOptionsMock = new Mock<IOptions<GoogleRapidApiSettings>>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _apifyOptionsMock = new Mock<IOptions<ApifySettings>>();

            _testTopicId = Guid.NewGuid();
            _testUserId = Guid.NewGuid();
            _testObjectId = Guid.NewGuid();

            // Options
            _googleApiOptionsMock.Setup(x => x.Value).Returns(new GoogleApiSettings { ApiKey = "dummy" });
            _rapidApiOptionsMock.Setup(x => x.Value).Returns(new GoogleRapidApiSettings {
                RapidAPIKey = "dummy-rapid",
                RapidAPIKey2 = "dummy-rapid2",
                RapidAPIKey3 = "dummy-rapid3",
            });
            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1",
                IV = "a1b2c3d4e5f6g7a8"
            });
            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel {
                BootstrapServers = "localhost:9092",
                TopicCrawl = "crawl-topic",
                Notification = "notification-topic",
            });
            _apifyOptionsMock.Setup(x => x.Value).Returns(new ApifySettings {
                Token = "encrypted-apify-key",
                ActorId = "actor/google-crawler"
            });

            // Redis
            _redisMock.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>())).Returns(_databaseMock.Object);

            // Service scope provider for helpers
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(_unitOfWorkMock.Object);
            serviceCollection.AddSingleton(_kafkaProducerServiceMock.Object);
            serviceCollection.AddSingleton(_redisMock.Object);
            var provider = serviceCollection.BuildServiceProvider();
            _serviceScopeMock.Setup(x => x.ServiceProvider).Returns(provider);
            _scopeFactoryMock.Setup(x => x.CreateScope()).Returns(_serviceScopeMock.Object);

            // Helpers
            _calculateRequestGoogle = new CalculateRequestGoogle(
                _redisMock.Object,
                new Mock<ILogger<CalculateRequestGoogle>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object);

            _sendNotification = new SendNotification(
                new Mock<ILogger<SendNotification>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object);

            var hubContextMock = new Mock<IHubContext<NotificationHub>>();
            _crawlingStatusHelper = new CrawlingStatusHelper(
                _redisMock.Object,
                hubContextMock.Object,
                new Mock<ILogger<CrawlingStatusHelper>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object,
                _sendNotification);

            _apiKeyUsageHelper = new ApiKeyUsageHelper(
                _redisMock.Object,
                _scopeFactoryMock.Object,
                new Mock<ILogger<ApiKeyUsageHelper>>().Object);

            // Default CommitAsync
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        }

        [TearDown]
        public void TearDown() {
            _apiKeyUsageHelper?.Dispose();
        }

        private SearchGoogleNewsHandler CreateHandler(HttpMessageHandler httpHandler) {
            var httpClient = new HttpClient(httpHandler);
            _httpClientFactoryMock.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

            return new SearchGoogleNewsHandler(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _loggerMock.Object,
                _googleApiOptionsMock.Object,
                _rapidApiOptionsMock.Object,
                _httpClientFactoryMock.Object,
                _kafkaProducerServiceMock.Object,
                _kafkaOptionsMock.Object,
                _apifyOptionsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _redisMock.Object,
                _crawlingStatusHelper,
                _apiKeyUsageHelper,
                _calculateRequestGoogle,
                _sendNotification);
        }

        private void SetupTopicAndKeywords(List<TopicKeyWords> keywords) {
            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Status = StatusCrawling.Pending };
            var topicQuery = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.FindAll(It.IsAny<System.Linq.Expressions.Expression<Func<Topics, bool>>>()))
                           .Returns(topicQuery);

            var keywordsQuery = keywords.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.TopicKeyWord.FindAll(It.IsAny<System.Linq.Expressions.Expression<Func<TopicKeyWords, bool>>>()))
                           .Returns(keywordsQuery);
        }

        private void SetupObject(string url) {
            var obj = new Objects { Id = _testObjectId, Url = url };
            var objQuery = new List<Objects> { obj }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Object.FindAll(It.IsAny<System.Linq.Expressions.Expression<Func<Objects, bool>>>()))
                           .Returns(objQuery);
        }

        private void SetupApiKeys(string googleApiCipher, string apifyApiCipher, bool setExceededGoogle = false, bool setExceededApify = false) {
            var list = new List<ApiKeys>
            {
                new ApiKeys
                {
                    Id = Guid.NewGuid(),
                    Note = "News scrapper",
                    ApiKey = googleApiCipher, // already encrypted string; handler will decrypt using EncryptionHelper
                    Status = setExceededGoogle ? ApikeyStatus.Exceeded : ApikeyStatus.OK,
                    ExpiresAt = DateTime.Now.AddDays(1)
                },
                new ApiKeys
                {
                    Id = Guid.NewGuid(),
                    Note = "Apify crawl",
                    ApiKey = apifyApiCipher, // already encrypted string; handler will decrypt using EncryptionHelper
                    Status = setExceededApify ? ApikeyStatus.Exceeded : ApikeyStatus.OK,
                    ExpiresAt = DateTime.Now.AddDays(1)
                }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(list);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTopicNotFound() {
            // Arrange: empty topic query
            _unitOfWorkMock.Setup(u => u.Topic.FindAll(It.IsAny<System.Linq.Expressions.Expression<Func<Topics, bool>>>()))
                           .Returns(new List<Topics>().AsQueryable().BuildMock());

            var handler = CreateHandler(new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK)));
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Is.EqualTo("Topic not found."));
        }

        [Test]
        public async Task Handle_ShouldNotifyAndStop_WhenGoogleApiKeyMissing() {
            // Arrange: topic + keywords
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            // Google key exists but empty to avoid null reference; Apify key OK
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Id = Guid.NewGuid(), Note = "News scrapper", ApiKey = "", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Id = Guid.NewGuid(), Note = "Apify crawl", ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) }
            }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            var handler = CreateHandler(new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK)));
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert: default response (not success). Verify we tried to update status
            Assert.That(result.IsSuccess, Is.False);
            _unitOfWorkMock.Verify(u => u.ApiKey.Update(It.IsAny<ApiKeys>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        }

        [Test]
        public async Task Handle_ShouldNotifyAndStop_WhenApifyApiKeyMissing() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            // Google OK, Apify empty
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Id = Guid.NewGuid(), Note = "News scrapper", ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) },
                new ApiKeys { Id = Guid.NewGuid(), Note = "Apify crawl", ApiKey = "", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) }
            }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            var handler = CreateHandler(new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK)));
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            _unitOfWorkMock.Verify(u => u.ApiKey.Update(It.IsAny<ApiKeys>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        }

        [Test]
        public async Task Handle_ShouldReturnSuccess_WhenNoKeywordsFound() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords>());
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var handler = CreateHandler(new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK)));
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.Data.Count, Is.EqualTo(0));
            StringAssert.Contains("No keywords found", result.Message);
        }

        [Test]
        public async Task Handle_ShouldMarkGoogleExceeded_WhenRapidApiReturnsForbidden() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var httpHandler = new DynamicHttpHandler((request) => {
                return new HttpResponseMessage(HttpStatusCode.Forbidden) { Content = new StringContent("{}") };
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            _unitOfWorkMock.Verify(u => u.ApiKey.Update(It.Is<ApiKeys>(k => k.Note == "News scrapper" && k.Status == ApikeyStatus.Exceeded)), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        }

        [Test]
        public async Task Handle_ShouldReturnNoNews_WhenRapidApiReturnsEmptyData() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var apiResponse = new { status = "OK", data = new object[] { } };
            var httpHandler = new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            StringAssert.Contains("No news results found", result.Message);
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Handle_ShouldReturnNoResultsAfterFiltering_WhenArticlesDoNotMatchKeywords() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var data = new[]
            {
                new { title = "completely unrelated", link = "https://example.com/a", source_name = "site", snippet = "none", published_datetime_utc = DateTime.UtcNow.ToString("o"), source_logo_url = "https://example.com/logo.png" }
            };
            var apiResponse = new { status = "OK", data };
            var httpHandler = new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Message, Does.Contain("No news results found").Or.Contain("after filtering"));
            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Handle_ShouldReturnNoNews_WhenRapidApiStatusNotOK() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var apiResponse = new { status = "ERROR", data = new object[] { } };
            var httpHandler = new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            StringAssert.Contains("No news results found", result.Message);
            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Handle_ShouldSkipNewsOlderThanPublishedDateAfter() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var older = DateTime.UtcNow.AddDays(-30).ToString("o");
            var data = new[]
            {
                new { title = "abc something", link = "https://example.com/old", source_name = "site", snippet = "abc", published_datetime_utc = older, source_logo_url = "https://example.com/logo.png" }
            };
            var apiResponse = new { status = "OK", data };
            var httpHandler = new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId, PublishedDateAfter = DateTime.UtcNow.AddDays(-7) };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            StringAssert.Contains("No news results found", result.Message);
            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Handle_ShouldReturnSpecialMessage_WhenNoContentCrawledFromApify() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            // RapidAPI returns one news that already exists in DB for current topic
            var link = "https://example.com/exist";
            var data = new[]
            {
                new { title = "abc news", link = link, source_name = "site", snippet = "abc", published_datetime_utc = DateTime.UtcNow.ToString("o"), source_logo_url = "https://example.com/logo.png" }
            };
            var apiResponse = new { status = "OK", data };
            var httpHandler = new StaticHttpHandler(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler(httpHandler);

            // Mock existing posts
            var existing = new List<Posts>
            {
                new Posts { Id = Guid.NewGuid(), OriginUrl = link, TopicId = _testTopicId }
            }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.FindAll(It.IsAny<System.Linq.Expressions.Expression<Func<Posts, bool>>>()))
                           .Returns(existing);

            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert: success with special message; no DB insert
            Assert.That(result.IsSuccess, Is.True);
            StringAssert.Contains("Không có bài viết nào được thu thập nội dung thực tế từ Apify", result.Message);
            _unitOfWorkMock.Verify(u => u.Post.Insert(It.IsAny<List<Posts>>()), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldReturnNoNews_WhenRapidApiThrowsException() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var httpHandler = new DynamicHttpHandler((request) => {
                throw new HttpRequestException("network error");
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            StringAssert.Contains("No news results found", result.Message);
            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Handle_ShouldIncludeSiteAndTimeParams_InRapidApiRequest() {
            // Arrange
            SetupTopicAndKeywords(new List<TopicKeyWords> { new TopicKeyWords { TopicId = _testTopicId, Keywords = "abc", IsActive = true } });
            SetupObject("https://news.example.com");
            SetupApiKeys(
                googleApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                apifyApiCipher: "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw");

            var capturedUris = new List<Uri>();
            var apiResponse = new { status = "OK", data = new object[] { } };
            var httpHandler = new DynamicHttpHandler((request) => {
                capturedUris.Add(request.RequestUri!);
                return new HttpResponseMessage(HttpStatusCode.OK) {
                    Content = new StringContent(JsonConvert.SerializeObject(apiResponse), Encoding.UTF8, "application/json")
                };
            });
            var handler = CreateHandler(httpHandler);
            var query = new SearchGoogleNewsQuery { TopicId = _testTopicId, ObjectId = _testObjectId, PublishedDateAfter = DateTime.UtcNow.AddDays(-3) };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(capturedUris.Count, Is.GreaterThan(0));
            var uri = capturedUris.First();
            StringAssert.Contains("source=news.example.com", uri.Query);
            StringAssert.Contains("time_published=7d", uri.Query);
        }

        private sealed class StaticHttpHandler : HttpMessageHandler {
            private readonly HttpResponseMessage _response;
            public StaticHttpHandler(HttpResponseMessage response) {
                _response = response;
            }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(CloneResponse(_response));

            private static HttpResponseMessage CloneResponse(HttpResponseMessage original) {
                var clone = new HttpResponseMessage(original.StatusCode);
                if (original.Content != null) {
                    var content = original.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    clone.Content = new StringContent(content, Encoding.UTF8, original.Content.Headers.ContentType?.MediaType ?? "application/json");
                }
                return clone;
            }
        }

        private sealed class DynamicHttpHandler : HttpMessageHandler {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
            public DynamicHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) {
                _responder = responder;
            }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(_responder(request));
        }
    }
}


