using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Handler.CrawlerYoutube;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.RequestYoutube;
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
using SLMS.Crawler.Tests.Helper;

namespace SLMS.Crawler.Tests.Youtube
{
    [TestFixture]
    public class GetChannelVideoHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private Mock<IOptions<YoutubeApiSettings>> _youtubeApiSettingsMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<GeminiApiSettings>> _geminiApiSettingsMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<IServiceProvider> _serviceProviderMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _databaseMock;
        private Mock<ILogger<GetChannelVideoHandler>> _loggerMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;

        // Create concrete instances for helper classes since we can't easily mock them
        private CrawlingStatusHelper _crawlingStatusHelper;
        private SendNotification _sendNotification;
        private CalculateRequestYoutube _calculateRequestYoutube;

        private GetChannelVideoHandler _handler;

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

            _apiKeyApiSettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            // 🟦 5. Init handler under test
            _handler = new GetChannelVideoHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _httpClient,
                _youtubeApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _geminiApiSettingsMock.Object,
                _kafkaProducerServiceMock.Object,
                _kafkaOptionsMock.Object,
                _serviceProviderMock.Object,
                _redisMock.Object,
                _loggerMock.Object,
                _calculateRequestYoutube,
                _crawlingStatusHelper,
                _sendNotification,
                _scopeFactoryMock.Object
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
            var command = new GetChannelCommand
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
            var command = new GetChannelCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();
            SetupApiKeyExceeded();

            SetupBasicMocks(topic, testObject, keywords);
            SetupRedisRunTopic(_testTopicId, "1");

            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.Exceeded, },
                new ApiKeys { Note = "Youtube scraper", ApiKey = "valid-youtube-key", Status = ApikeyStatus.OK, }
            }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenYoutubeApiKeyIsExceeded()
        {
            // Arrange
            var command = new GetChannelCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, testObject, keywords);
            SetupRedisRunTopic(_testTopicId, "1");

            // Only Gemini key exists, no YouTube key
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "valid-gemini-key", Status = ApikeyStatus.OK, },
                new ApiKeys { Note = "Youtube scraper", ApiKey = "valid-youtube-key", Status = ApikeyStatus.Exceeded, }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("429"));
                Assert.That(result.Message, Is.EqualTo("Youtube API đã hết hạn, tiếp tục các platform khác."));
            });
        }

        [Test]
        public async Task Handle_ShouldReturnError_WhenChannelIdExtractionFails()
        {
            // Arrange
            var command = new GetChannelCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, testObject, keywords);
            SetupValidApiKeys();
            SetupRedisRunTopic(_testTopicId, "1");

            // Setup HTTP response for channel extraction to return "Exceeded"
            SetupHttpResponse(HttpStatusCode.Forbidden, "{}");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
            Assert.That(result.Message, Is.EqualTo("Youtube API đã hết hạn, tiếp tục các platform khác."));
        }
        [Test]
        public async Task Handle_ShouldReturnSuccess_WhenCrawlingVideosSuccessfully()
        {
            // Arrange
            var command = new GetChannelCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId,
                PublishAfter = DateTime.UtcNow.AddDays(-7),
                MaxPostPerObject = "10"
            };

            var topic = CreateTestTopic();
            var testObject = CreateTestObject();
            var keywords = CreateTestKeywords();

            SetupBasicMocks(topic, testObject, keywords);
            SetupValidApiKeys();

            // Setup Redis - QUAN TRỌNG: Phải mock đầy đủ
            SetupRedisRunTopic(_testTopicId, "1");

            // Mock chi tiết hơn cho Redis quota
            _databaseMock.Setup(x => x.StringGetAsync($"total_request_YoutubeLimit", It.IsAny<CommandFlags>()))
                        .ReturnsAsync("1000");
            _databaseMock.Setup(x => x.StringGetAsync($"total_request_UsedYoutube", It.IsAny<CommandFlags>()))
                        .ReturnsAsync("0");
            _databaseMock.Setup(x => x.StringGetAsync($"total_request_UsedYoutube_Topic_{_testTopicId}", It.IsAny<CommandFlags>()))
                        .ReturnsAsync("0");

            // Mock ScriptEvaluateAsync để trả về 1 (thành công)
            _databaseMock.Setup(x => x.ScriptEvaluateAsync(
                    It.IsAny<string>(),
                    It.IsAny<RedisKey[]>(),
                    It.IsAny<RedisValue[]>(),
                    It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1)); // QUAN TRỌNG: Trả về RedisResult với giá trị 1

            // Setup YouTube API responses
            SetupSuccessfulYoutubeResponses();

            // Setup post insertion
            var mockPosts = new List<Posts>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.FindAll(It.IsAny<Expression<Func<Posts, bool>>>()))
                          .Returns(mockPosts);

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));

            // Verify Redis interactions
            _databaseMock.Verify(x => x.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()), Times.AtLeastOnce());
        }

        [Test]
        public async Task Handle_ShouldHandleGeneralException_WhenUnexpectedErrorOccurs()
        {
            // Arrange
            var command = new GetChannelCommand
            {
                TopicId = _testTopicId,
                ObjectId = _testObjectId
            };

            // Mock các dependency cơ bản
            var topic = CreateTestTopic();
            SetupBasicMocks(topic, null, new List<TopicKeyWords>());

            // Setup để throw exception ngay từ đầu
            _unitOfWorkMock
                .Setup(u => u.Topic.GetById(_testTopicId, It.IsAny<Ref<CheckError>>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Mock Redis để tránh null reference
            SetupRedisRunTopic(_testTopicId, "1");
            _databaseMock.Setup(x => x.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
                Assert.That(result.Message, Does.Contain("Có lỗi đã xảy ra khi thu thập dữ liệu bằng youtube."));
            });
        }

        #region Helper Methods

        private void SetupConfigurations()
        {
            _youtubeApiSettingsMock.Setup(x => x.Value).Returns(new YoutubeApiSettings
            {
                BaseUrl = "https://www.googleapis.com/youtube/v3"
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
            _calculateRequestYoutube = new CalculateRequestYoutube(
                _redisMock.Object,
                new Mock<ILogger<CalculateRequestYoutube>>().Object,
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
                Url = "https://www.youtube.com/c/TestChannel"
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
            // Fix: Remove the Ref<CheckError> parameter for GetById calls
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null)).ReturnsAsync(topic);
            _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId, null)).ReturnsAsync(testObject);

            // Setup keywords
            var keywordsMock = keywords.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.TopicKeyWord.FindAll(It.IsAny<System.Linq.Expressions.Expression<System.Func<TopicKeyWords, bool>>>()))
                          .Returns(keywordsMock);

            // Setup CommitAsync
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            // Setup Update methods
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.Post.Insert(It.IsAny<Posts>()));
            _unitOfWorkMock.Setup(u => u.Post.Update(It.IsAny<Posts>()));
        }

        private void SetupValidApiKeys()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "encrypted-gemini-key", Status = ApikeyStatus.OK },
                new ApiKeys { Note = "Youtube scraper",
                    ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                    Status = ApikeyStatus.OK,
                    ExpiresAt = DateTime.Now.AddDays(1),
                    QuotaUsed = 0,
                    QuotaLimit = 1000,
                    IsActive = true
                }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupApiKeyExceeded()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "encrypted-gemini-key", Status = ApikeyStatus.Exceeded },
                new ApiKeys { Note = "Youtube scraper", ApiKey = "encrypted-youtube-key", Status = ApikeyStatus.OK, ExpiresAt = DateTime.Now.AddDays(1) }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }


        private void SetupHttpResponse(HttpStatusCode statusCode, string content)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content)
            };

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(response);
        }

        private void SetupSuccessfulYoutubeResponses()
        {
            var channelSearchResponse = @"{
        ""items"": [
            {
                ""id"": {
                    ""kind"": ""youtube#channel"",
                    ""channelId"": ""UC123456""
                },
                ""snippet"": {
                    ""title"": ""Test Channel"",
                    ""channelId"": ""UC123456""
                }
            }
        ]
    }";

            var searchResponse = @"{
        ""items"": [
            {
                ""id"": { 
                    ""kind"": ""youtube#video"",
                    ""videoId"": ""test-video-1"" 
                },
                ""snippet"": {
                    ""title"": ""Test Video with test keyword"",
                    ""channelId"": ""UC123456"",
                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                    ""thumbnails"": {
                        ""default"": {
                            ""url"": ""https://example.com/thumbnail.jpg""
                        }
                    }
                }
            }
        ],
        ""nextPageToken"": null
    }";

            var statsResponse = @"{
        ""items"": [
            {
                ""id"": ""test-video-1"",
                ""statistics"": {
                    ""viewCount"": ""1000"",
                    ""likeCount"": ""50"",
                    ""commentCount"": ""10""
                }
            }
        ]
    }";

            var channelResponse = @"{
        ""items"": [
            {
                ""id"": ""UC123456"",
                ""snippet"": {
                    ""title"": ""Test Channel"",
                    ""thumbnails"": {
                        ""default"": {
                            ""url"": ""https://example.com/avatar.jpg""
                        }
                    }
                }
            }
        ]
    }";

            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(channelSearchResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(searchResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(statsResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(channelResponse)
                });
        }

        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor()
        {
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }

        private void InitMocks()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);

            _youtubeApiSettingsMock = new Mock<IOptions<YoutubeApiSettings>>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _geminiApiSettingsMock = new Mock<IOptions<GeminiApiSettings>>();
            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();

            _serviceProviderMock = new Mock<IServiceProvider>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _loggerMock = new Mock<ILogger<GetChannelVideoHandler>>();

            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
        }


        private void SetupRedisRunTopic(Guid topicId, RedisValue value)
        {
            _databaseMock.Setup(x =>
                x.StringGetAsync($"run_topic_{topicId}", It.IsAny<CommandFlags>()))
                .ReturnsAsync(value);
        }

        private void SetupRedisQuota(Guid topicId)
        {
            // Setup StringGetAsync mocks - sử dụng RedisValue thay vì string
            _databaseMock.Setup(x => x.StringGetAsync($"total_request_YoutubeLimit", It.IsAny<CommandFlags>()))
                        .ReturnsAsync((RedisValue)"1000"); // Chuyển sang RedisValue

            _databaseMock.Setup(x => x.StringGetAsync($"total_request_UsedYoutube", It.IsAny<CommandFlags>()))
                        .ReturnsAsync((RedisValue)"0");

            _databaseMock.Setup(x => x.StringGetAsync($"total_request_UsedYoutube_Topic_{topicId}", It.IsAny<CommandFlags>()))
                        .ReturnsAsync((RedisValue)"0");

            // Setup ScriptEvaluateAsync mock - chi tiết hơn
            _databaseMock.Setup(x => x.ScriptEvaluateAsync(
                    It.IsAny<string>(),
                    It.IsAny<RedisKey[]>(),
                    It.IsAny<RedisValue[]>(),
                    It.IsAny<CommandFlags>()))
                .ReturnsAsync((string script, RedisKey[] keys, RedisValue[] values, CommandFlags flags) =>
                {
                    // Kiểm tra logic script nếu cần
                    if (script.Contains("INCRBY"))
                    {
                        // Giả lập thành công
                        return RedisResult.Create(1);
                    }
                    return RedisResult.Create(0);
                });
        }
    }
    #endregion
}
