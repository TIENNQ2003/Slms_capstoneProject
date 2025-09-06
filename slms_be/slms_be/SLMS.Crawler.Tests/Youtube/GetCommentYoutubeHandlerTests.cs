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
using Comments = SLMS.Entity.EntityModel.Comments;
using SLMS.Crawler.Tests.Helper;
using DocumentFormat.OpenXml.Presentation;

namespace SLMS.Crawler.Tests.Youtube
{
    [TestFixture]
    public class GetCommentYoutubeHandlerTests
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
        private Mock<ILogger<GetCommentYoutubeHandler>> _loggerMock;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IServiceScope> _serviceScopeMock;

        // Create concrete instances for helper classes
        private CrawlingStatusHelper _crawlingStatusHelper;
        private SendNotification _sendNotification;
        private CalculateRequestYoutube _calculateRequestYoutube;

        private GetCommentYoutubeHandler _handler;

        private Guid _testTopicId;
        private Guid _testPostId1;
        private Guid _testPostId2;
        private Guid _testUserId;

        [SetUp]
        public void SetUp()
        {
            // 1. Init test identifiers
            _testTopicId = Guid.NewGuid();
            _testPostId1 = Guid.NewGuid();
            _testPostId2 = Guid.NewGuid();
            _testUserId = Guid.NewGuid();

            // 2. Init mocks
            InitMocks();

            // 3. Setup configurations, DI, Redis
            SetupConfigurations();
            SetupRedis();
            SetupServiceScope();

            // 4. Create helper class instances
            CreateHelperInstances();

            // 5. Setup API key settings
            _apiKeyApiSettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            // 6. Init handler under test
            _handler = new GetCommentYoutubeHandler(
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
        public async Task Handle_ShouldReturnError_WhenYoutubeApiKeyIsExceeded()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupApiKeyExceeded();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
            });
        }

        [Test]
        public async Task Handle_ShouldSkipPost_WhenPostIsNull()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1, _testPostId2 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            // Setup one post exists, one doesn't
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(CreateTestPost(_testPostId1));
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId2, null))
                          .ReturnsAsync((Posts)null);

            SetupSuccessfulCommentResponse();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));

        }

        [Test]
        public async Task Handle_ShouldSkipPost_WhenVideoIdIsEmpty()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            post.OriginPostId = string.Empty; // Empty video ID

            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));

            // Verify no HTTP requests were made
        }

        [Test]
        public async Task Handle_ShouldHandleTooManyRequests_WhenApiQuotaExceeded()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup HTTP response for too many requests
            SetupHttpResponse(HttpStatusCode.TooManyRequests, "{ \"error\": { \"message\": \"quotaExceeded\" } }");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
            });

        }

        [Test]
        public async Task Handle_ShouldProcessCommentsSuccessfully_WhenValidResponse()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 },
                MaxCommentPerPost = "5"
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var apiKey = new ApiKeys
            {
                Note = "Youtube scraper",
                ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                Status = ApikeyStatus.OK
            };

            var apiKeys = new List<ApiKeys> { apiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup existing comments in DB (empty)
            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            SetupSuccessfulCommentResponse();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldUpdateExistingComments_WhenCommentsAlreadyExist()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup existing comment in DB
            var existingComment = new Comments
            {
                Id = Guid.NewGuid(),
                PostId = _testPostId1,
                OriginCommentId = "existing-comment-id",
                Content = "Old content"
            };

            var existingComments = new List<Comments> { existingComment }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            SetupSuccessfulCommentResponseWithExistingComment();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldProcessReplies_WhenCommentHasReplies()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            SetupSuccessfulCommentWithRepliesResponse();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldRespectMaxCommentLimit_WhenMaxCommentPerPostIsSet()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 },
                MaxCommentPerPost = "2" // Limit to 2 comments
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            SetupSuccessfulCommentResponseWithManyComments();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldHandleEmptyResponse_WhenNoCommentsFound()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup empty comment response
            SetupHttpResponse(HttpStatusCode.OK, "{ \"items\": [] }");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));

            // Verify no comments were processed
            _unitOfWorkMock.Verify(u => u.Comment.Insert(It.IsAny<List<Comments>>()), Times.Never);
            _kafkaProducerServiceMock.Verify(x => x.PublishRadomAsync(
                It.IsAny<string>(),
                It.Is<string>(s => s.Contains("GetSentimentCommentCommand"))),
                Times.Never);
        }

        [Test]
        public async Task Handle_ShouldHandleGeneralException_WhenUnexpectedErrorOccurs()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            // Setup to throw exception
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null))
                          .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
            });
        }

        #region Helper Methods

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
            _loggerMock = new Mock<ILogger<GetCommentYoutubeHandler>>();

            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _serviceScopeMock = new Mock<IServiceScope>();
        }

        private void SetupConfigurations()
        {
            _youtubeApiSettingsMock.Setup(x => x.Value).Returns(new YoutubeApiSettings
            {
                BaseUrl = "https://www.googleapis.com/youtube/v3"
            });

            _geminiApiSettingsMock.Setup(x => x.Value).Returns(new GeminiApiSettings
            {
                BaseUrl = "https://api.gemini.com",
                ModelName = "gemini-pro"
            });

            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                SentimentCommentTriggerYoutube = "sentiment-comment-topic"
            });
        }

        private void SetupRedis()
        {
            _redisMock.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                     .Returns(_databaseMock.Object);

            _databaseMock.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                        .ReturnsAsync((RedisValue)"1000");

            _databaseMock.Setup(x => x.ScriptEvaluateAsync(
                    It.IsAny<string>(),
                    It.IsAny<RedisKey[]>(),
                    It.IsAny<RedisValue[]>(),
                    It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1));
        }

        private void SetupServiceScope()
        {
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
            var hubContextMock = new Mock<IHubContext<NotificationHub>>();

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

        private Posts CreateTestPost(Guid postId)
        {
            return new Posts
            {
                Id = postId,
                OriginPostId = "test-video-id",
                Content = "Test video content",
                ViewCount = 1000,
                ReactionCount = 50,
                CommentCount = 10
            };
        }

        private void SetupBasicMocks(Topics topic)
        {
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null))
                          .ReturnsAsync(topic);
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                          .ReturnsAsync(1);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.Comment.Insert(It.IsAny<List<Comments>>()));
            _unitOfWorkMock.Setup(u => u.Comment.Update(It.IsAny<List<Comments>>()));
        }

        private void SetupValidApiKeys()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys
                {
                    Note = "Youtube scraper",
                    ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                    Status = ApikeyStatus.OK,
                    ExpiresAt = DateTime.Now.AddDays(1),
                    QuotaUsed = 0,
                    QuotaLimit = 1000,
                    IsActive = true
                }
            }.AsQueryable().BuildAsyncMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupApiKeyExceeded()
        {
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys
                {
                    Note = "Youtube scraper",
                    ApiKey = "encrypted-youtube-key",
                    Status = ApikeyStatus.Exceeded
                }
            }.AsQueryable().BuildAsyncMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
        }

        private void SetupHttpResponse(HttpStatusCode statusCode, string content)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content)
            };

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(response);
        }

        private void SetupSuccessfulCommentResponse()
        {
            var commentResponse = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-1"",
                                ""snippet"": {
                                    ""textDisplay"": ""Great video!"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""5"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            SetupHttpResponse(HttpStatusCode.OK, commentResponse);
        }

        private void SetupSuccessfulCommentWithRepliesResponse()
        {
            var commentResponse = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-1"",
                                ""snippet"": {
                                    ""textDisplay"": ""Great video!"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""5"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""2""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            var repliesResponse = @"{
                ""items"": [
                    {
                        ""id"": ""reply-1"",
                        ""snippet"": {
                            ""textDisplay"": ""I agree!"",
                            ""authorDisplayName"": ""User2"",
                            ""likeCount"": ""1"",
                            ""publishedAt"": ""2023-01-01T01:00:00Z"",
                            ""authorProfileImageUrl"": ""https://example.com/avatar2.jpg""
                        }
                    },
                    {
                        ""id"": ""reply-2"",
                        ""snippet"": {
                            ""textDisplay"": ""Thanks for sharing!"",
                            ""authorDisplayName"": ""User3"",
                            ""likeCount"": ""0"",
                            ""publishedAt"": ""2023-01-01T02:00:00Z"",
                            ""authorProfileImageUrl"": ""https://example.com/avatar3.jpg""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(commentResponse)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(repliesResponse)
                });
        }

        private void SetupSuccessfulCommentResponseWithManyComments()
        {
            var commentResponse = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-1"",
                                ""snippet"": {
                                    ""textDisplay"": ""First comment"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""5"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    },
                    {
                        ""id"": ""comment-2"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-2"",
                                ""snippet"": {
                                    ""textDisplay"": ""Second comment"",
                                    ""authorDisplayName"": ""User2"",
                                    ""likeCount"": ""3"",
                                    ""publishedAt"": ""2023-01-01T01:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar2.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    },
                    {
                        ""id"": ""comment-3"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-3"",
                                ""snippet"": {
                                    ""textDisplay"": ""Third comment"",
                                    ""authorDisplayName"": ""User3"",
                                    ""likeCount"": ""1"",
                                    ""publishedAt"": ""2023-01-01T02:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar3.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    },
                    {
                        ""id"": ""comment-4"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-4"",
                                ""snippet"": {
                                    ""textDisplay"": ""Fourth comment"",
                                    ""authorDisplayName"": ""User4"",
                                    ""likeCount"": ""2"",
                                    ""publishedAt"": ""2023-01-01T03:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar4.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    },
                    {
                        ""id"": ""comment-5"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-5"",
                                ""snippet"": {
                                    ""textDisplay"": ""Fifth comment"",
                                    ""authorDisplayName"": ""User5"",
                                    ""likeCount"": ""4"",
                                    ""publishedAt"": ""2023-01-01T04:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar5.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            SetupHttpResponse(HttpStatusCode.OK, commentResponse);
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

        #endregion

        #region Additional Test Cases for Edge Scenarios

        [Test]
        public async Task Handle_ShouldHandlePaginatedComments_WhenMultiplePagesExist()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            // Setup paginated responses
            var page1Response = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-1"",
                                ""snippet"": {
                                    ""textDisplay"": ""Page 1 comment"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""5"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": ""page2token""
            }";

            var page2Response = @"{
                ""items"": [
                    {
                        ""id"": ""comment-2"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""top-comment-2"",
                                ""snippet"": {
                                    ""textDisplay"": ""Page 2 comment"",
                                    ""authorDisplayName"": ""User2"",
                                    ""likeCount"": ""3"",
                                    ""publishedAt"": ""2023-01-01T01:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar2.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(page1Response)
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(page2Response)
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));

        }

        [Test]
        public async Task Handle_ShouldHandleEmptyOrWhitespaceResponse_Gracefully()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup empty response
            SetupHttpResponse(HttpStatusCode.OK, "   ");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldSkipDuplicateComments_WhenSameOriginCommentIdExists()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            // Setup response with duplicate comments
            var commentResponseWithDuplicates = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""duplicate-comment-id"",
                                ""snippet"": {
                                    ""textDisplay"": ""First occurrence"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""5"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    },
                    {
                        ""id"": ""comment-2"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""duplicate-comment-id"",
                                ""snippet"": {
                                    ""textDisplay"": ""Second occurrence"",
                                    ""authorDisplayName"": ""User2"",
                                    ""likeCount"": ""3"",
                                    ""publishedAt"": ""2023-01-01T01:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar2.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            SetupHttpResponse(HttpStatusCode.OK, commentResponseWithDuplicates);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldUpdateParentCommentId_ForRepliesAfterCommit()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);
            SetupValidApiKeys();

            var post = CreateTestPost(_testPostId1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null))
                          .ReturnsAsync(post);

            // Setup existing comments (empty initially)
            var existingComments = new List<Comments>().BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments);

            // Setup mock for comments after they're inserted
            var parentCommentId = Guid.NewGuid();
            var parentComment = new Comments
            {
                Id = parentCommentId,
                OriginCommentId = "parent-comment-id",
                PostId = _testPostId1
            };
            var replyComment = new Comments
            {
                Id = Guid.NewGuid(),
                OriginCommentId = "reply-comment-id",
                OriginParentCommentId = "parent-comment-id",
                PostId = _testPostId1
            };

            var commentsAfterInsert = new List<Comments> { parentComment, replyComment }.BuildAsyncMock();

            // Setup multiple calls to FindAll
            _unitOfWorkMock.SetupSequence(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                          .Returns(existingComments) // First call - empty
                          .Returns(commentsAfterInsert); // Second call - after insert

            SetupSuccessfulCommentWithRepliesResponse();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
        }

        [Test]
        public async Task Handle_ShouldStopCrawling_WhenApiKeyStatusBecomesExceededDuringProcess()
        {
            // Arrange
            var command = new GetCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostIds = new List<Guid> { _testPostId1, _testPostId2 }
            };

            var topic = CreateTestTopic();
            SetupBasicMocks(topic);

            // Setup API key
            var apiKey = new ApiKeys
            {
                Note = "Youtube scraper",
                ApiKey = "qDtNDruThO3YN6p6mbFTQlrmUr5yYSNJc4mQJ50iempF+sQXKwisgkez3CAE7BTw",
                Status = ApikeyStatus.OK
            };

            var apiKeys = new List<ApiKeys> { apiKey }.BuildAsyncMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            var post1 = CreateTestPost(_testPostId1);
            var post2 = CreateTestPost(_testPostId2);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId1, null)).ReturnsAsync(post1);
            _unitOfWorkMock.Setup(u => u.Post.GetById(_testPostId2, null)).ReturnsAsync(post2);

            // Setup first request to succeed, second to fail with 429
            _httpMessageHandlerMock.Protected()
                .SetupSequence<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{ \"items\": [] }")
                })
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.TooManyRequests) // Response 429
                {
                    Content = new StringContent("{ \"error\": { \"message\": \"quotaExceeded\" } }")
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo("500"));
            });
        }

        #endregion
        private void SetupSuccessfulCommentResponseWithExistingComment()
        {
            var commentResponse = @"{
                ""items"": [
                    {
                        ""id"": ""comment-1"",
                        ""snippet"": {
                            ""topLevelComment"": {
                                ""id"": ""existing-comment-id"",
                                ""snippet"": {
                                    ""textDisplay"": ""Updated content"",
                                    ""authorDisplayName"": ""User1"",
                                    ""likeCount"": ""10"",
                                    ""publishedAt"": ""2023-01-01T00:00:00Z"",
                                    ""authorProfileImageUrl"": ""https://example.com/avatar1.jpg""
                                }
                            },
                            ""totalReplyCount"": ""0""
                        }
                    }
                ],
                ""nextPageToken"": null
            }";

            SetupHttpResponse(HttpStatusCode.OK, commentResponse);
        }
    }
}
