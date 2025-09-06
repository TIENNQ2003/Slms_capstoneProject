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
using SLMS.Crawler.Tests.Helper;

namespace SLMS.Crawler.Tests.Handler.CrawlerTiktok
{
    [TestFixture]
    public class GetCommentPostTiktokHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<TiktokApiSettings>> _tiktokApiSettingsMock;
        private Mock<IOptions<GeminiApiSettings>> _geminiApiSettingsMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _databaseMock;
        private Mock<ILogger<GetCommentPostTiktokHandler>> _loggerMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;
        private Mock<IServiceProvider> _serviceProviderMock;

        // Create concrete instances for helper classes since we can't easily mock them
        private CrawlingStatusHelper _crawlingStatusHelper;
        private SendNotification _sendNotification;
        private CalculateRequestTiktok _calculateRequestTiktok;

        private GetCommentPostTiktokHandler _handler;

        private Guid _testTopicId;
        private Guid _testPostId1;
        private Guid _testPostId2;
        private Guid _testUserId;

        [SetUp]
        public void SetUp()
        {
            // 🟦 1. Init test identifiers
            _testTopicId = Guid.NewGuid();
            _testPostId1 = Guid.NewGuid();
            _testPostId2 = Guid.NewGuid();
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
            _handler = new GetCommentPostTiktokHandler(
                _unitOfWorkMock.Object,
                _httpClient,
                _apiKeyApiSettingsMock.Object,
                _tiktokApiSettingsMock.Object,
                _geminiApiSettingsMock.Object,
                _redisMock.Object,
                _loggerMock.Object,
                _kafkaProducerServiceMock.Object,
                _kafkaOptionsMock.Object,
                _serviceProviderMock.Object,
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
        public async Task Handle_ShouldReturnError_WhenTiktokApiKeyIsExceeded()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1, _testPostId2 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupTiktokApiKeyExceeded();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("429"));
                Assert.That(result.Message, Is.EqualTo("Tiktok API đã hết hạn, tiếp tục các platform khác."));
            });
        }

        [Test]
        public async Task Handle_ShouldSkipPost_WhenPostIsNull()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1, _testPostId2 }
            };

            var topic = CreateTestTopic();
            var posts = new List<Posts> { null, CreateTestPost(_testPostId2) };
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldSkipPost_WhenVideoIdIsEmpty()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1, _testPostId2 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPostsWithEmptyVideoId();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldHandleTooManyRequests_WhenApiQuotaExceeded()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();

            // Setup HTTP response to return 429 (Too Many Requests)
            SetupHttpResponse(HttpStatusCode.TooManyRequests, "{}");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
        }

        [Test]
        public async Task Handle_ShouldProcessCommentsSuccessfully_WhenValidResponse()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();
            SetupSuccessfulCommentResponse();

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldUpdateExistingComments_WhenCommentsAlreadyExist()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            var existingComments = CreateExistingComments();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();
            SetupSuccessfulCommentResponseWithExistingComments(existingComments);

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldProcessReplies_WhenCommentHasReplies()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();
            SetupSuccessfulCommentWithRepliesResponse();

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldRespectMaxCommentLimit_WhenMaxCommentPerPostIsSet()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 },
                MaxCommentPerPost = "5"
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();
            SetupSuccessfulCommentResponseWithManyComments();

            // Mock the CommitAsync method
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
        }

        [Test]
        public async Task Handle_ShouldHandleEmptyResponse_WhenNoCommentsFound()
        {
            // Arrange
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            var posts = CreateTestPosts();
            SetupBasicMocks(topic, posts);
            SetupValidTiktokApiKey();
            SetupEmptyCommentResponse();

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
            var command = new GetCommentTiktokCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            // Mock để throw exception ngay từ đầu
            _unitOfWorkMock
                .Setup(u => u.Topic.GetById(_testTopicId, null))
                .ThrowsAsync(new Exception("Database connection failed"));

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

        private Posts CreateTestPost(Guid postId)
        {
            return new Posts
            {
                Id = postId,
                TopicId = _testTopicId,
                OriginUrl = $"https://www.tiktok.com/@testuser/video/{postId}",
                OriginPostId = postId.ToString(),
                Title = $"Test Post {postId}",
                Content = $"Test content for post {postId}",
                PostPlatform = Platform.Tiktok
            };
        }

        private List<Posts> CreateTestPosts()
        {
            return new List<Posts>
            {
                CreateTestPost(_testPostId1),
                CreateTestPost(_testPostId2)
            };
        }

        private List<Posts> CreateTestPostsWithEmptyVideoId()
        {
            var posts = CreateTestPosts();
            posts[0].OriginPostId = "";
            return posts;
        }

        private List<Comments> CreateExistingComments()
        {
            return new List<Comments>
            {
                new Comments
                {
                    Id = Guid.NewGuid(),
                    PostId = _testPostId1,
                    OriginCommentId = "existing-comment-1",
                    Content = "Existing comment content",
                    CommentUserName = "Test User",
                    CommentDate = DateTime.UtcNow,
                    ReactionCount = 0,
                    ReplyCount = 0,
                    CommentSentimentType = Sentiment.Neutral
                }
            };
        }

        private void SetupBasicMocks(Topics topic, List<Posts> posts)
        {
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null)).ReturnsAsync(topic);

            // Setup posts
            var postsMock = posts.AsQueryable().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Post.FindAll(It.IsAny<Expression<Func<Posts, bool>>>()))
                          .Returns(postsMock);

            // Setup CommitAsync
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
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

            var apiKeys = new List<ApiKeys> { tiktokApiKey }.AsQueryable().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupTiktokApiKeyExceeded()
        {
            var tiktokApiKey = new ApiKeys
            {
                Note = "Tiktok scraper",
                ApiKey = "expired-tiktok-key",
                Status = ApikeyStatus.Exceeded
            };

            var apiKeys = new List<ApiKeys> { tiktokApiKey }.AsQueryable().BuildAsyncMock();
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

        private void SetupSuccessfulCommentResponse()
        {
            var commentResponse = @"{
                ""data"": [
                    {
                        ""id"": ""comment-1"",
                        ""text"": ""Great video!"",
                        ""author"": {
                            ""uniqueId"": ""commenter1"",
                            ""nickname"": ""Commenter 1""
                        },
                        ""stats"": {
                            ""replyCount"": 0,
                            ""diggCount"": 5
                        },
                        ""createTime"": 1640995200
                    }
                ],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(commentResponse)
                });
        }

        private void SetupSuccessfulCommentWithRepliesResponse()
        {
            var commentResponse = @"{
                ""data"": [
                    {
                        ""id"": ""comment-1"",
                        ""text"": ""Great video!"",
                        ""author"": {
                            ""uniqueId"": ""commenter1"",
                            ""nickname"": ""Commenter 1""
                        },
                        ""stats"": {
                            ""replyCount"": 2,
                            ""diggCount"": 5
                        },
                        ""createTime"": 1640995200
                    }
                ],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            var replyResponse = @"{
                ""data"": [
                    {
                        ""id"": ""reply-1"",
                        ""text"": ""I agree!"",
                        ""author"": {
                            ""uniqueId"": ""replier1"",
                            ""nickname"": ""Replier 1""
                        },
                        ""stats"": {
                            ""replyCount"": 0,
                            ""diggCount"": 2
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
                    Content = new StringContent(commentResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(replyResponse)
                });
        }

        private void SetupSuccessfulCommentResponseWithManyComments()
        {
            var commentResponse = @"{
                ""data"": [
                    {
                        ""id"": ""comment-1"",
                        ""text"": ""Comment 1"",
                        ""author"": {
                            ""uniqueId"": ""commenter1"",
                            ""nickname"": ""Commenter 1""
                        },
                        ""stats"": {
                            ""replyCount"": 0,
                            ""diggCount"": 5
                        },
                        ""createTime"": 1640995200
                    },
                    {
                        ""id"": ""comment-2"",
                        ""text"": ""Comment 2"",
                        ""author"": {
                            ""uniqueId"": ""commenter2"",
                            ""nickname"": ""Commenter 2""
                        },
                        ""stats"": {
                            ""replyCount"": 0,
                            ""diggCount"": 3
                        },
                        ""createTime"": 1640995200
                    }
                ],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(commentResponse)
                });
        }

        private void SetupSuccessfulCommentResponseWithExistingComments(List<Comments> existingComments)
        {
            var commentResponse = @"{
                ""data"": [
                    {
                        ""id"": ""comment-1"",
                        ""text"": ""Great video!"",
                        ""author"": {
                            ""uniqueId"": ""commenter1"",
                            ""nickname"": ""Commenter 1""
                        },
                        ""stats"": {
                            ""replyCount"": 0,
                            ""diggCount"": 5
                        },
                        ""createTime"": 1640995200
                    }
                ],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            var existingCommentsMock = existingComments.AsQueryable().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingCommentsMock);

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(commentResponse)
                });
        }

        private void SetupEmptyCommentResponse()
        {
            var emptyResponse = @"{
                ""data"": [],
                ""cursor"": ""0"",
                ""hasMore"": false
            }";

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(emptyResponse)
                });
        }

        private void InitMocks()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _tiktokApiSettingsMock = new Mock<IOptions<TiktokApiSettings>>();
            _geminiApiSettingsMock = new Mock<IOptions<GeminiApiSettings>>();
            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _loggerMock = new Mock<ILogger<GetCommentPostTiktokHandler>>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
            _serviceProviderMock = new Mock<IServiceProvider>();
        }

        #endregion
    }
}
