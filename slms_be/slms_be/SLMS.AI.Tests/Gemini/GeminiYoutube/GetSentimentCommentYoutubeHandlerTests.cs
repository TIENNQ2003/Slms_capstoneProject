using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using NUnit.Framework;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Handler.Gemini.GeminiYoutube;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.Kafka;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.AI.Command.GeminiPrompt;
using System.Linq.Expressions;
namespace SLMS.AI.Tests.Gemini.GeminiYoutube
{
    [TestFixture]
    public class GetSentimentCommentYoutubeHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IOptions<GeminiApiSettings>> _geminiApiSettingsMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<ILogger<GetSentimentCommentYoutubeHandler>> _loggerMock;
        private HttpClient _httpClient;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<TokenGeminiHelper> _tokenGeminiHelperMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _redisDatabaseMock;
        private SendNotification _sendNotification;
        private GetSentimentCommentYoutubeHandler _handler;
        private TokenGeminiHelper _tokenGeminiHelper;

        private Guid _testTopicId;
        private Guid _testUserId;
        private Guid _testPostId;
        private Guid _testCommentId1;
        private Guid _testCommentId2;
        private string _prompt = "Bạn là một chuyên gia phân tích truyền thông mạng xã hội.\r\n\r\nTôi sẽ cung cấp cho bạn một bài đăng với các thống kê: lượt xem, lượt thích, số lượng bình luận và danh sách chi tiết các bình luận từ người dùng. Hãy giúp tôi thực hiện hai nhiệm vụ sau và chỉ trả về một object JSON hợp lệ duy nhất. Không được viết thêm bất kỳ văn bản mô tả, markdown, tiêu đề hay ký tự nào ngoài JSON.\r\n\r\n---\r\n\r\nPhần 1 – Phân tích sắc thái từng bình luận:\r\n\r\nVới mỗi bình luận trong danh sách, hãy đánh giá sắc thái cảm xúc theo thang điểm:\r\n\r\n- 0: Tích cực\r\n- 1: Tiêu cực\r\n- 2: Trung lập\r\n\r\nTrả kết quả dưới dạng object \"\"commentSentiment\"\" gồm các cặp id: {content, reactionCount, sentiment} như sau:\r\n\r\n{\r\n  \"\"commentSentiment\"\": {\r\n    \"\"41013b2c-1e1a-476e-a07c-f5188234805f\"\": {\r\n      \"\"content\"\": \"\"Nội dung này hay thật\"\",\r\n      \"\"reactionCount\"\": 24,\r\n      \"\"sentiment\"\": 0\r\n    },\r\n    \"\"ccf3aa3d-c43e-47b3-8294-13dd3baf41b8\"\": {\r\n      \"\"content\"\": \"\"tạm được\"\",\r\n      \"\"reactionCount\"\": 50,\r\n      \"\"sentiment\"\": 2\r\n    }\r\n  }\r\n}\r\n\r\nTuyệt đối không thêm dấu markdown hoặc bất kỳ dòng văn bản nào khác ngoài object JSON.\r\nĐây là dữ liệu đầu vào:\r\n{htmlContent}";

        [SetUp]
        public void Setup()
        {
            var setting = new Settings { Type = "comment sentiment", Content = _prompt };
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _geminiApiSettingsMock = new Mock<IOptions<GeminiApiSettings>>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _loggerMock = new Mock<ILogger<GetSentimentCommentYoutubeHandler>>();
            _httpClient = new HttpClient();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _tokenGeminiHelperMock = new Mock<TokenGeminiHelper>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _redisDatabaseMock = new Mock<IDatabase>();

            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            var settingsMock = new List<Settings> { setting }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Setting.GetQueryable()).Returns(settingsMock);
            // Tạo mock scope và service provider
            var serviceScopeMock = new Mock<IServiceScope>();
            var serviceProviderMock = new Mock<IServiceProvider>();
            // Mock IEventBusProducerService
            var kafkaProducerMock = new Mock<IEventBusProducerService>();
            kafkaProducerMock.Setup(x => x.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                           .Returns(Task.CompletedTask);

            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                SentimentPostTriggerYoutube = "sentiment-topic",
            });

            serviceProviderMock
                .Setup(x => x.GetService(typeof(IUnitOfWork)))
                .Returns(_unitOfWorkMock.Object);

            serviceProviderMock
                .Setup(x => x.GetService(typeof(IEventBusProducerService)))
                .Returns(kafkaProducerMock.Object);

            serviceScopeMock
                .Setup(x => x.ServiceProvider)
                .Returns(serviceProviderMock.Object);

            _scopeFactoryMock
                .Setup(x => x.CreateScope())
                .Returns(serviceScopeMock.Object);

            _redisMock.Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(_redisDatabaseMock.Object);

            CreateHelperInstances();

            _apiKeyApiSettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            // Setup KafkaSettingsViewModel
            _kafkaOptionsMock.Setup(opt => opt.Value).Returns(new KafkaSettingsViewModel
            {
                Notification = "test-notification-topic",
                CrawlingNotification = "test-crawling-notification-topic"
            });

            _testTopicId = Guid.NewGuid();
            _testUserId = Guid.NewGuid();
            _testPostId = Guid.NewGuid();
            _testCommentId1 = Guid.NewGuid();
            _testCommentId2 = Guid.NewGuid();

            // Setup base handler dependencies
            _geminiApiSettingsMock.Setup(x => x.Value).Returns(new GeminiApiSettings
            {
                BaseUrl = "https://generativelanguage.googleapis.com/v1beta/",
                ModelName = "gemini-2.0-flash",
            });

            _handler = new GetSentimentCommentYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                _httpClient,
                _sendNotification,
                _tokenGeminiHelper,
                _redisMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenNoCommentsFound()
        {
            // Arrange
            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = new Dictionary<Guid, PromptComment>() // Empty comments
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var post = new Posts { Id = _testPostId, Title = "Test Post", TopicId = _testTopicId };


            var mockTopics = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            var postQueryable = new List<Posts> { post }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postQueryable);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("404"));
            Assert.That(result.Message, Is.EqualTo("Không tìm thấy bình luận để phân tích."));
        }

        [Test]
        public async Task Handle_ShouldUpdateCommentSentiment_WhenGeminiReturnsValidResponse()
        {
            // Arrange
            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = new Dictionary<Guid, PromptComment>
                {
                    { _testCommentId1, new PromptComment { Content = "This is a positive comment!" } },
                    { _testCommentId2, new PromptComment { Content = "This is a negative comment." } }
                }
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var post = new Posts
            {
                Id = _testPostId,
                Title = "Test Post",
                TopicId = _testTopicId,
                CommentCount = 2,
                ReactionCount = 10,
                ViewCount = 100,
                ReshareCount = 5,
                Topic = topic
            };

            var comment1 = new Comments { Id = _testCommentId1, PostId = _testPostId };
            var comment2 = new Comments { Id = _testCommentId2, PostId = _testPostId };
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G", Status = ApikeyStatus.OK }
            }.AsQueryable().BuildMock();

            var geminiResponse = @"{
    ""CommentSentiment"": [
        {
            ""Id"": """ + _testCommentId1 + @""",
            ""sentiment"": 0
        },
        {
            ""Id"": """ + _testCommentId2 + @""",
            ""sentiment"": 1
        }
    ]
}";


            var mockTopics = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            var postQueryable = new List<Posts> { post }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postQueryable);

            var commentQueryable = new List<Comments> { comment1, comment2 }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                        .Returns(commentQueryable);

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Mock HTTP response từ Gemini API
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            var escapedGeminiResponse = JsonConvert.SerializeObject(geminiResponse);

            var geminiApiResponse = $@"{{
    ""candidates"": [
        {{
            ""content"": {{
                ""parts"": [
                    {{
                        ""text"": {escapedGeminiResponse}
                    }}
                ]
            }}
        }}
    ],
    ""usageMetadata"": {{
        ""totalTokenCount"": 100
    }}
}}";

            httpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(geminiApiResponse)
                });

            _handler = new GetSentimentCommentYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
            Assert.That(result.Message, Is.EqualTo("lấy dữ liệu thành công."));
        }

        [Test]
        public async Task Handle_ShouldReturn429_WhenGeminiApiExceeded()
        {
            // Arrange
            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = new Dictionary<Guid, PromptComment>
                {
                    { _testCommentId1, new PromptComment { Content = "Test comment" } }
                }
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var post = new Posts
            {
                Id = _testPostId,
                Title = "Test Post",
                TopicId = _testTopicId,
                CommentCount = 1,
                ReactionCount = 10,
                ViewCount = 100,
                ReshareCount = 5,
                Topic = topic
            };

            var geminiApiKey = new ApiKeys
            {
                Id = Guid.NewGuid(),
                Note = "Gemini",
                Status = ApikeyStatus.OK,
                ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G"
            };

            var mockTopics = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            var postQueryable = new List<Posts> { post }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postQueryable);

            var apiKeysMock = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeysMock);

            // Mock HTTP response with 429 Too Many Requests
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            httpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.TooManyRequests,
                    Content = new StringContent("Rate limit exceeded")
                });

            _handler = new GetSentimentCommentYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
            Assert.That(result.Message, Is.EqualTo("Gemini API đã hết hạn."));
        }

        [Test]
        public async Task Handle_ShouldHandleBatchProcessing_WithMultipleComments()
        {
            // Arrange
            var commentMap = new Dictionary<Guid, PromptComment>();
            var comments = new List<Comments>();

            // Tạo 25 comments để test batch processing (mỗi batch 10 comments)
            for (int i = 0; i < 25; i++)
            {
                var commentId = Guid.NewGuid();
                commentMap.Add(commentId, new PromptComment { Content = $"Comment content {i}" });
                comments.Add(new Comments { Id = commentId, PostId = _testPostId });
            }

            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = commentMap
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var post = new Posts
            {
                Id = _testPostId,
                Title = "Test Post",
                TopicId = _testTopicId,
                CommentCount = 25,
                ReactionCount = 100,
                ViewCount = 1000,
                ReshareCount = 50,
                Topic = topic
            };

            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G", Status = ApikeyStatus.OK }
            }.AsQueryable().BuildMock();

            var mockTopics = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            var postQueryable = new List<Posts> { post }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postQueryable);

            var commentQueryable = comments.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Comment.FindAll(It.IsAny<Expression<Func<Comments, bool>>>()))
                        .Returns(commentQueryable);

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Mock HTTP response - sẽ được gọi 3 lần (3 batches)
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            var geminiResponse = @"{""CommentSentiment"":[]}";
            var escapedGeminiResponse = JsonConvert.SerializeObject(geminiResponse);

            var geminiApiResponse = $@"{{
    ""candidates"": [
        {{
            ""content"": {{
                ""parts"": [
                    {{
                        ""text"": {escapedGeminiResponse}
                    }}
                ]
            }}
        }}
    ],
    ""usageMetadata"": {{
        ""totalTokenCount"": 50
    }}
}}";

            httpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(geminiApiResponse)
                });

            _handler = new GetSentimentCommentYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
            Assert.That(result.Message, Is.EqualTo("lấy dữ liệu thành công."));

            // Verify rằng HTTP request được gọi 3 lần (3 batches: 10+10+5)
            httpMessageHandler.Protected().Verify(
                "SendAsync",
                Times.Exactly(3),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            );
        }

        [Test]
        public async Task Handle_ShouldHandleException_AndReturn500()
        {
            // Arrange
            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = new Dictionary<Guid, PromptComment>
                {
                    {
                        _testCommentId1,
                        new PromptComment{
                            Id = _testCommentId1,
                            Content="Great",
                            ReactionCount=1
                        }
                    }
                }
            };

            // Setup để ném exception
            _unitOfWorkMock.Setup(u => u.Topic.GetById(_testTopicId, null!))
                      .ThrowsAsync(new Exception("Database connection failed"));
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Is.EqualTo("Đã xảy ra lỗi hệ thống."));
        }

        [Test]
        public async Task Handle_ShouldUpdateApiKeyStatus_WhenApiExceeded()
        {
            // Arrange
            var command = new GetSentimentCommentYoutubeCommand
            {
                TopicId = _testTopicId,
                PostId = _testPostId,
                CommentMap = new Dictionary<Guid, PromptComment>
                {
                    {
                        _testCommentId1,
                        new PromptComment{
                            Id = _testCommentId1,
                            Content="Great",
                            ReactionCount=1
                        }
                    }
                }
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var post = new Posts
            {
                Id = _testPostId,
                Title = "Test Post",
                TopicId = _testTopicId,
                CommentCount = 1,
                ReactionCount = 10,
                ViewCount = 100,
                ReshareCount = 5,
                Topic = topic
            };

            var geminiApiKey = new ApiKeys
            {
                Id = Guid.NewGuid(),
                Note = "Gemini",
                Status = ApikeyStatus.OK,
                ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G"
            };

            var mockTopics = new List<Topics> { topic }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            var postQueryable = new List<Posts> { post }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postQueryable);

            var apiKeysMock = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeysMock);

            // Mock FirstOrDefaultAsync cho ApiKey
            var apiKeysQueryable = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(apiKeysQueryable);

            // Mock HTTP response with 429 Too Many Requests
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            httpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.TooManyRequests,
                    Content = new StringContent("Rate limit exceeded")
                });

            _handler = new GetSentimentCommentYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
        }

        private void CreateHelperInstances()
        {
            _sendNotification = new SendNotification(
                new Mock<ILogger<SendNotification>>().Object,
                _scopeFactoryMock.Object,
                _kafkaOptionsMock.Object
            );

            _tokenGeminiHelper = new TokenGeminiHelper(
                _redisMock.Object,
                new Mock<ILogger<TokenGeminiHelper>>().Object
            );
        }
    }
}