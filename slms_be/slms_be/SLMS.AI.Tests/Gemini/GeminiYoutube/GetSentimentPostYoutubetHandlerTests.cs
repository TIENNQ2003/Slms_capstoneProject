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
using SLMS.AI.Command.PostPromptCommand;
using SLMS.AI.Handler.Gemini.GeminiYoutube;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.Kafka;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
// Add this using statement for IEventBusProducerService - adjust namespace as needed
// using YourProject.Interfaces; // Replace with actual namespace for IEventBusProducerService

namespace SLMS.AI.Tests.Gemini.GeminiYoutube
{
    [TestFixture]
    public class GetSentimentPostYoutubeHandlerTest
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IOptions<GeminiApiSettings>> _geminiApiSettingsMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<ILogger<GetSentimentPostYoutubeHandler>> _loggerMock;
        private HttpClient _httpClient;
        private Mock<IServiceScopeFactory> _scopeFactoryMock;
        private Mock<IEventBusProducerService> _kafkaProducerServiceMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaOptionsMock;
        private Mock<TokenGeminiHelper> _tokenGeminiHelperMock;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IDatabase> _redisDatabaseMock;
        private SendNotification _sendNotification;
        private GetSentimentPostYoutubeHandler _handler;
        private TokenGeminiHelper _tokenGeminiHelper;
        private Guid _testTopicId;
        private Guid _testUserId;
        private Guid _testPostId1;
        private Guid _testPostId2;
        private string _prompt = "Analyze sentiment for posts. Return JSON format: {\"sentiments\": {\"post_id\": sentiment_value}}. Values: 0=Positive, 1=Negative, 2=Neutral. Data: {htmlContent}";

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _geminiApiSettingsMock = new Mock<IOptions<GeminiApiSettings>>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _loggerMock = new Mock<ILogger<GetSentimentPostYoutubeHandler>>();
            _httpClient = new HttpClient();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _tokenGeminiHelperMock = new Mock<TokenGeminiHelper>();
            _redisMock = new Mock<IConnectionMultiplexer>();
            _redisDatabaseMock = new Mock<IDatabase>();

            _kafkaProducerServiceMock = new Mock<IEventBusProducerService>();
            _kafkaOptionsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            // Tạo mock scope và service provider - FIX: Sử dụng concrete type thay vì mock
            var serviceScopeMock = new Mock<IServiceScope>();
            var serviceProviderMock = new Mock<IServiceProvider>();

            // Mock IEventBusProducerService để tránh lỗi null reference
            var kafkaProducerMock = new Mock<IEventBusProducerService>();
            kafkaProducerMock.Setup(x => x.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                           .Returns(Task.CompletedTask);

            _kafkaOptionsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                SentimentPostTriggerYoutube = "sentiment-topic",
            });
            // FIX: Setup GetService thay vì GetRequiredService để tránh extension method
            serviceProviderMock
                .Setup(x => x.GetService(typeof(IUnitOfWork)))
                .Returns(_unitOfWorkMock.Object);

            serviceProviderMock
                .Setup(x => x.GetService(typeof(IEventBusProducerService)))
                .Returns(kafkaProducerMock.Object);

            // Trả về mock service provider từ scope
            serviceScopeMock
                .Setup(x => x.ServiceProvider)
                .Returns(serviceProviderMock.Object);

            // Trả về mock scope khi gọi CreateScope()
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

            // Setup KafkaSettingsViewModel to avoid null reference
            _kafkaOptionsMock.Setup(opt => opt.Value).Returns(new KafkaSettingsViewModel
            {
                Notification = "test-notification-topic",
                CrawlingNotification = "test-crawling-notification-topic"
            });

            _testTopicId = Guid.NewGuid();
            _testUserId = Guid.NewGuid();
            _testPostId1 = Guid.NewGuid();
            _testPostId2 = Guid.NewGuid();

            // Setup base handler dependencies
            _geminiApiSettingsMock.Setup(x => x.Value).Returns(new GeminiApiSettings
            {
                BaseUrl = "https://generativelanguage.googleapis.com/v1beta/",
                ModelName = "gemini-2.0-flash",
            });

            _handler = new GetSentimentPostYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                _httpClient,
                _sendNotification,
                _tokenGeminiHelper,
                new Mock<IServiceProvider>().Object,
                _redisMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldUpdatePostSentiment_WhenGeminiReturnsValidResponse()
        {
            // Arrange
            var command = new GetSentimentPostYoutubeCommand
            {
                TopicId = _testTopicId,
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand { Id = _testPostId1, Content = "Post 1 content" },
                    new PostPromptCommand { Id = _testPostId2, Content = "Post 2 content" }
                }
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var setting = new Settings { Type = "post sentiment", Content = _prompt };
            var post1 = new Posts { Id = _testPostId1 };
            var post2 = new Posts { Id = _testPostId2 };
            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys { Note = "Gemini", ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G", Status = ApikeyStatus.OK }
            }.AsQueryable().BuildMock();
            var geminiResponse = @"{
    ""sentiments"": {
        """ + _testPostId1 + @""": 1,
        """ + _testPostId2 + @""": 0
    }
}";



            // Setup async-compatible mocks
            var topicsMock = new List<Topics> { topic }.AsQueryable().BuildMock();
            var settingsMock = new List<Settings> { setting }.AsQueryable().BuildMock();
            var postsMock = new List<Posts> { post1, post2 }.AsQueryable().BuildMock();

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock
                .Setup(x => x.GetService(typeof(IUnitOfWork)))
                .Returns(_unitOfWorkMock.Object);

            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(topicsMock);
            _unitOfWorkMock.Setup(u => u.Setting.GetQueryable()).Returns(settingsMock);
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(postsMock);
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Mock HTTP response từ Gemini API
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            // Dùng Newtonsoft.Json để escape chuẩn JSON
            var escapedGeminiResponse = JsonConvert.SerializeObject(geminiResponse); // đã bao gồm dấu "" ngoài và escape \r, \n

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

            _handler = new GetSentimentPostYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                new Mock<IServiceProvider>().Object,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
            Assert.That(result.Message, Is.EqualTo("Cập nhật thành công."));
        }

        [Test]
        public async Task Handle_ShouldReturn429_WhenGeminiApiExceeded()
        {
            // Arrange
            var command = new GetSentimentPostYoutubeCommand
            {
                TopicId = _testTopicId,
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand { Id = _testPostId1, Content = "Post 1 content" }
                }
            };

            var topic = new Topics { Id = _testTopicId, UserId = _testUserId, Name = "Test Topic" };
            var setting = new Settings { Type = "post sentiment", Content = "Test prompt template" };
            var geminiApiKey = new ApiKeys
            {
                Id = Guid.NewGuid(),
                Note = "Gemini",
                Status = ApikeyStatus.OK,
                ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G"
            };

            // Setup async-compatible mocks
            var topicsMock = new List<Topics> { topic }.AsQueryable().BuildMock();
            var settingsMock = new List<Settings> { setting }.AsQueryable().BuildMock();
            var apiKeysMock = new List<ApiKeys> { geminiApiKey }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(topicsMock);
            _unitOfWorkMock.Setup(u => u.Setting.GetQueryable()).Returns(settingsMock);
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

            _handler = new GetSentimentPostYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                new Mock<IServiceProvider>().Object,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
            Assert.That(result.Message, Is.EqualTo("Gemini API đã hết hạn."));
        }

        [Test]
        public async Task Handle_ShouldHandleParseError_WhenGeminiReturnsInvalidResponse()
        {
            // Arrange
            var command = new GetSentimentPostYoutubeCommand
            {
                TopicId = _testTopicId,
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand { Id = _testPostId1, Content = "Post 1 content" }
                }
            };

            var topic = new Topics
            {
                Id = _testTopicId,
                UserId = _testUserId,
                Name = "Test Topic"
            };

            var setting = new Settings
            {
                Type = "post sentiment",
                Content = "Test prompt template"
            };

            var apiKey = new ApiKeys
            {
                Note = "Gemini",
                Status = ApikeyStatus.OK,
                ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G"
            };

            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable())
                .Returns(new List<Topics> { topic }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(u => u.Setting.GetQueryable())
                .Returns(new List<Settings> { setting }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(new List<ApiKeys> { apiKey }.AsQueryable().BuildMock());

            // Mock HTTP response with invalid JSON
            var httpMessageHandler = new Mock<HttpMessageHandler>();
            var invalidGeminiApiResponse = @"{
                ""candidates"": [
                    {
                        ""content"": {
                            ""parts"": [
                                {
                                    ""text"": ""Invalid JSON response""
                                }
                            ]
                        }
                    }
                ],
                ""usageMetadata"": {
                    ""totalTokenCount"": 50
                }
            }";

            httpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(invalidGeminiApiResponse)
                });

            _handler = new GetSentimentPostYoutubeHandler(
                _unitOfWorkMock.Object,
                _geminiApiSettingsMock.Object,
                _apiKeyApiSettingsMock.Object,
                _loggerMock.Object,
                new HttpClient(httpMessageHandler.Object),
                _sendNotification,
                _tokenGeminiHelper,
                new Mock<IServiceProvider>().Object,
                _redisMock.Object
            );

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Does.Contain("Đã xảy ra lỗi hệ thống"));
        }

        [Test]
        public async Task Handle_ShouldHandleMissingTopic_WithErrorResponse()
        {
            // Arrange
            var command = new GetSentimentPostYoutubeCommand
            {
                TopicId = _testTopicId,
                ListPostPromptCommand = new List<PostPromptCommand>()
            };

            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable())
                .Returns(new List<Topics>().AsQueryable().BuildMock());

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Does.Contain("Đã xảy ra lỗi hệ thống"));
        }

        [Test]
        public async Task Handle_ShouldHandleMissingSetting_WithErrorResponse()
        {
            // Arrange
            var command = new GetSentimentPostYoutubeCommand
            {
                TopicId = _testTopicId,
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand { Id = _testPostId1, Content = "Post 1 content" }
                }
            };

            var topic = new Topics
            {
                Id = _testTopicId,
                UserId = _testUserId,
                Name = "Test Topic"
            };

            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable())
                .Returns(new List<Topics> { topic }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(u => u.Setting.GetQueryable())
                .Returns(new List<Settings>().AsQueryable().BuildMock());

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Does.Contain("Đã xảy ra lỗi hệ thống"));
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