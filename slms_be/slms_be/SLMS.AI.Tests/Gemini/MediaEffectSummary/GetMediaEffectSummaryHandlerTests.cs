using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Handler.Gemini.GeminiMediaEffectSummary;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.AI.ViewModel.Kafka;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using MockQueryable.Moq;
using Microsoft.Extensions.Hosting;
using SLMS.Data.Infrastructure.Interfaces;
using StackExchange.Redis;

namespace SLMS.AI.Tests.Gemini.MediaEffectSummary
{
    [TestFixture]
    internal class GetMediaEffectSummaryHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IOptions<GeminiApiSettings>> _mockGeminiApiSettings;
        private Mock<IOptions<ApiKeyApiSettings>> _mockApiKeyApiSettings;
        private Mock<HttpClient> _mockHttpClient;
        private SendNotification _sendNotification;
        private Mock<IDatabase> _databaseMock;
        private TokenGeminiHelper _tokenGeminiHelper;
        private Mock<IRepository<Posts>> _mockPostRepository;
        private Mock<IRepository<Topics>> _mockTopicRepository;
        private Mock<IRepository<ApiKeys>> _mockApiKeyRepository;
        private Mock<IConnectionMultiplexer> _redisMock;
        private Mock<IRepository<Settings>> _mockSettingRepository;
        private Mock<ILogger<SendNotification>> _mockLogger;
        private Mock<IServiceScopeFactory> _mockScopeFactory;
        private Mock<IOptions<KafkaSettingsViewModel>> _mockKafkaOptions;

        private TestableGetMediaEffectSummaryHandler _handler;
        private GeminiApiSettings _geminiApiSettings;
        private ApiKeyApiSettings _apiKeyApiSettings;
        private string _prompt = "### PROMPT PHÂN TÍCH MỨC ĐỘ LAN TỎA VIDEO TRÊN MẠNG XÃ HỘI\r\n\r\n#### VAI TRÒ\r\nBạn là chuyên gia phân tích truyền thông số với chuyên môn về đo lường hiệu quả nội dung trên các nền tảng mạng xã hội. Nhiệm vụ của bạn là đánh giá và phân tích mức độ lan tỏa của video dựa trên các chỉ số tương tác thực tế.\r\n\r\n#### DỮ LIỆU ĐẦU VÀO\r\nBạn sẽ nhận được các thông số sau:\r\n- `mediaEffect` (số nguyên từ 0–4):\r\n  - 0: Rất thấp – Ít hoặc không có tác động lan tỏa\r\n  - 1: Thấp – Tác động hạn chế trong nhóm nhỏ\r\n  - 2: Trung bình – Lan tỏa ở mức độ vừa phải\r\n  - 3: Cao – Lan tỏa rộng rãi, thu hút nhiều sự chú ý\r\n  - 4: Rất cao – Lan tỏa mạnh mẽ, có thể trở thành xu hướng\r\n\r\n- `sentiments` (mảng số nguyên): Danh sách cảm xúc của các bình luận:\r\n  - 0: Tích cực (hài lòng, khen ngợi, ủng hộ)\r\n  - 1: Tiêu cực (chỉ trích, phản đối, không hài lòng)\r\n  - 2: Trung lập (không thiên về tích cực hay tiêu cực)\r\n\r\n- `viewCount` (số nguyên): Tổng số lượt xem video\r\n- `commentCount` (số nguyên): Tổng số bình luận\r\n- `reactionCount` (số nguyên): Tổng số lượt thích/phản ứng\r\n\r\n#### YÊU CẦU PHÂN TÍCH\r\n\r\n##### PHÂN TÍCH ĐỊNH LƯỢNG\r\n- Phân tích tỷ lệ cảm xúc trong bình luận\r\n- So sánh các chỉ số với ngưỡng chuẩn của từng mức độ lan tỏa\r\n\r\n##### PHÂN TÍCH ĐỊNH TÍNH\r\n- Giải thích tại sao video đạt được mức độ lan tỏa này\r\n- Đánh giá chất lượng tương tác dựa trên tỷ lệ cảm xúc\r\n- Nhận định về tiềm năng lan tỏa tiếp theo\r\n\r\n#### CÁC YẾU TỐ CẦN QUAN TÂM\r\n- Sự cân bằng giữa lượt xem và tương tác\r\n- Tỷ lệ bình luận tiêu cực có thể ảnh hưởng đến lan tỏa\r\n- Mức độ tranh cãi (controversy) thể hiện qua phân bố cảm xúc\r\n- Dấu hiệu của nội dung viral tiềm năng\r\n\r\n#### ĐỊNH DẠNG ĐẦU RA\r\nTrả về JSON với cấu trúc sau:\r\n```json\r\n{\r\n  \"summary\": {\r\n    \"overallAssessment\": \"Đánh giá tổng quan về mức độ lan tỏa\",\r\n    \"sentimentAnalysis\": \"Phân tích phân bố cảm xúc và ý nghĩa\",\r\n    \"viralPotential\": \"Đánh giá tiềm năng lan tỏa và xu hướng\",\r\n    \"recommendations\": \"Khuyến nghị cho chiến lược nội dung tiếp theo\"\r\n  }\r\n}\r\n```\r\n\r\n#### NGUYÊN TẮC PHÂN TÍCH\r\n- **Khách quan**: Dựa hoàn toàn trên dữ liệu số\r\n- **Toàn diện**: Xem xét tất cả các chỉ số và mối liên hệ\r\n- **Thực tế**: Tránh đưa ra kết luận không có căn cứ\r\n- **Hữu ích**: Cung cấp insight có thể áp dụng thực tế\r\n\r\n**Chỉ sử dụng tiếng Việt trong toàn bộ phân tích.**\r\n Đây là dữ liệu đầu vào:\r\n {htmlContent}";
        [SetUp]
        public void Setup()
        {
            // Initialize Redis mock first since other components depend on it
            _redisMock = new Mock<IConnectionMultiplexer>();
            _databaseMock = new Mock<IDatabase>();
            _redisMock.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>())).Returns(_databaseMock.Object);

            // Initialize other mocks
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockGeminiApiSettings = new Mock<IOptions<GeminiApiSettings>>();
            _mockApiKeyApiSettings = new Mock<IOptions<ApiKeyApiSettings>>();
            _mockHttpClient = new Mock<HttpClient>();
            _mockLogger = new Mock<ILogger<SendNotification>>();
            _mockScopeFactory = new Mock<IServiceScopeFactory>();
            _mockKafkaOptions = new Mock<IOptions<KafkaSettingsViewModel>>();

            // Repository mocks
            _mockPostRepository = new Mock<IRepository<Posts>>();
            _mockTopicRepository = new Mock<IRepository<Topics>>();
            _mockApiKeyRepository = new Mock<IRepository<ApiKeys>>();
            _mockSettingRepository = new Mock<IRepository<Settings>>();

            // Setup settings
            _geminiApiSettings = new GeminiApiSettings
            {
                BaseUrl = "https://generativelanguage.googleapis.com/v1beta/",
                ModelName = "gemini-2.0-flash"
            };
            _apiKeyApiSettings = new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1",
                IV = "a1b2c3d4e5f6g7a8"
            };

            var kafkaSettings = new KafkaSettingsViewModel
            {
                Notification = "test-topic"
            };

            _mockGeminiApiSettings.Setup(x => x.Value).Returns(_geminiApiSettings);
            _mockApiKeyApiSettings.Setup(x => x.Value).Returns(_apiKeyApiSettings);
            _mockKafkaOptions.Setup(x => x.Value).Returns(kafkaSettings);

            // Setup unit of work
            _mockUnitOfWork.Setup(x => x.Post).Returns(_mockPostRepository.Object);
            _mockUnitOfWork.Setup(x => x.Topic).Returns(_mockTopicRepository.Object);
            _mockUnitOfWork.Setup(x => x.ApiKey).Returns(_mockApiKeyRepository.Object);
            _mockUnitOfWork.Setup(x => x.Setting).Returns(_mockSettingRepository.Object);

            // Create real instances with mocked dependencies
            _sendNotification = new SendNotification(
                _mockLogger.Object,
                _mockScopeFactory.Object,
                _mockKafkaOptions.Object
            );

            _tokenGeminiHelper = new TokenGeminiHelper(
                    _redisMock.Object,
                    new Mock<ILogger<TokenGeminiHelper>>().Object
                );

            // Create testable handler instance
            _handler = new TestableGetMediaEffectSummaryHandler(
                _mockUnitOfWork.Object,
                _mockGeminiApiSettings.Object,
                _mockApiKeyApiSettings.Object,
                _mockHttpClient.Object,
                _sendNotification,
                _tokenGeminiHelper
            );
        }

        #region Input Validation Tests
        [Test]
        public async Task Handle_WhenPostNotFound_ShouldReturnNotFound()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 }
            };

            var emptyPost = new List<Posts>().AsQueryable().BuildMock();
            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(emptyPost);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("404"));
            Assert.That(result.Message, Is.EqualTo("Không tìm thấy bài viết."));
            Assert.That(result.Data, Is.Null);
        }

        [Test]
        public async Task Handle_WhenTopicNotFound_ShouldReturnNotFound()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 }
            };

            var Post = new List<Posts>
            {
                new Posts { Id = postId, TopicId = topicId }
            }.AsQueryable().BuildMock();

            var emptyTopics = new List<Topics>().AsQueryable().BuildMock();

            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(Post);
            _mockTopicRepository.Setup(x => x.GetQueryable()).Returns(emptyTopics);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("404"));
            Assert.That(result.Message, Is.EqualTo("Không tìm thấy chủ đề."));
            Assert.That(result.Data, Is.Null);
        }

        [Test]
        public async Task Handle_WhenSentimentsIsNull_ShouldReturnBadRequest()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = null!
            };

            var Post = new List<Posts>
            {
                new Posts { Id = postId, TopicId = topicId }
            }.AsQueryable().BuildMock();

            var topics = new List<Topics>
            {
                new Topics { Id = topicId, UserId = userId }
            }.AsQueryable().BuildMock();

            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(Post);
            _mockTopicRepository.Setup(x => x.GetQueryable()).Returns(topics);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("400"));
            Assert.That(result.Message, Is.EqualTo("Danh sách sentiment không thể rỗng."));
            Assert.That(result.Data, Is.Null);
        }

        #endregion

        #region Success Tests

        [Test]
        public async Task Handle_WhenApiKeyExceeded_ShouldReturnForbidden()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 }
            };
            var settings = new List<Settings>
            {
                new Settings
                {
                    Id = new Guid(),
                    Type="media effect",
                    Content=_prompt
                }
            }.AsQueryable().BuildMock();

            var apiKeys = new List<ApiKeys>
            {
                new ApiKeys
                {
                    Id = new Guid(),
                    Note="Gemini",
                    Platform="GoogleAI",
                    Status=ApikeyStatus.Exceeded
                }
            }.AsQueryable().BuildMock();
            var Post = new List<Posts>
            {
                new Posts { Id = postId, TopicId = topicId,ReactionCount=10,ViewCount=2000,CommentCount=100 }
            }.AsQueryable().BuildMock();

            var topics = new List<Topics>
            {
                new Topics { Id = topicId, UserId = userId }
            }.AsQueryable().BuildMock();

            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(Post);
            _mockTopicRepository.Setup(x => x.GetQueryable()).Returns(topics);
            _mockApiKeyRepository.Setup(x => x.GetQueryable()).Returns(apiKeys);
            _mockSettingRepository.Setup(x => x.GetQueryable()).Returns(settings);

            // Setup handler to return isExceeded = true
            _handler.SetupGetMediaEffectSummaryResult(null, true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("429"));
            Assert.That(result.Message, Is.EqualTo("Lỗi API Gemini: đã vượt quota hoặc bị giới hạn."));
            Assert.That(result.Data, Is.Null);
        }
        [Test]
        public async Task Handle_WhenValidRequest_ShouldReturnSuccess()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 },
            };

            var settings = new List<Settings>
        {
            new Settings
            {
                Id = Guid.NewGuid(),
                Type = "media effect",
                Content = _prompt
            }
        }.AsQueryable().BuildMock();

            var apiKeys = new List<ApiKeys>
        {
            new ApiKeys
            {
                Id = Guid.NewGuid(),
                Note = "Gemini",
                Platform = "GoogleAI",
                ApiKey = "ZIbIUVMX3ki5CC/Q13DIujdzi82hJ5NZKuCdomp8TWlaqEsSpogu8iLZYJ8SJ13G",
                Status = ApikeyStatus.OK
            }
        }.AsQueryable().BuildMock();

            var Post = new List<Posts>
        {
            new Posts { Id = postId, TopicId = topicId, ReactionCount = 10, ViewCount = 2000, CommentCount = 100, MediaEffectType=0 }
        }.AsQueryable().BuildMock();

            var topics = new List<Topics>
        {
            new Topics { Id = topicId, UserId = userId }
        }.AsQueryable().BuildMock();

            // Setup Redis mocks
            _databaseMock.Setup(x => x.StringGetAsync($"total_request_UsedGoogleAI_Topic_{topicId}", It.IsAny<CommandFlags>()))
                .ReturnsAsync("0");

            _databaseMock.Setup(x => x.ScriptEvaluateAsync(
                    It.IsAny<string>(),
                    It.IsAny<RedisKey[]>(),
                    It.IsAny<RedisValue[]>(),
                    It.IsAny<CommandFlags>()))
                .ReturnsAsync(RedisResult.Create(1)); // Match your Lua script return value

            // Setup repository mocks
            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(Post);
            _mockTopicRepository.Setup(x => x.GetQueryable()).Returns(topics);
            _mockApiKeyRepository.Setup(x => x.GetQueryable()).Returns(apiKeys);
            _mockSettingRepository.Setup(x => x.GetQueryable()).Returns(settings);

            var expectedResponse = new MediaEffectResponse
            {
                Summary = "Test summary"
            };

            _handler.SetupGetMediaEffectSummaryResult(expectedResponse, false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("200"));
            Assert.That(result.Data, Is.Not.Null);
        }

        [Test]
        public async Task Handle_WhenAnalysisFails_ShouldReturnInternalServerError()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 }
            };

            var Post = new List<Posts>
            {
                new Posts { Id = postId, TopicId = topicId }
            }.AsQueryable().BuildMock();

            var topics = new List<Topics>
            {
                new Topics { Id = topicId, UserId = userId }
            }.AsQueryable().BuildMock();

            _mockPostRepository.Setup(x => x.GetQueryable()).Returns(Post);
            _mockTopicRepository.Setup(x => x.GetQueryable()).Returns(topics);

            // Setup handler to return null result (analysis failed)
            _handler.SetupGetMediaEffectSummaryResult(null, false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Is.EqualTo("Không thể phân tích hiệu ứng truyền thông."));
            Assert.That(result.Data, Is.Null);
        }

        #endregion

        #region Exception Handling Tests

        [Test]
        public async Task Handle_WhenGenericExceptionThrown_ShouldReturnInternalServerError()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var command = new MediaEffectPromptCommand
            {
                PostId = postId,
                Sentiments = new List<int> { 1, 2, 3 }
            };

            _mockPostRepository.Setup(x => x.GetQueryable())
                .Throws(new Exception("Generic error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Does.Contain("Đã xảy ra lỗi hệ thống"));
        }


        #endregion

        [TearDown]
        public void TearDown()
        {
            _handler = null!;
        }
    }

    // Testable version of the handler that allows us to control GetMediaEffectSummary behavior
    public class TestableGetMediaEffectSummaryHandler : GetMediaEffectSummaryHandler
    {
        private MediaEffectResponse? _mockResponse;
        private bool _mockIsExceeded;

        public TestableGetMediaEffectSummaryHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper)
            : base(unitOfWork, geminiApiSettings, apiKeyApiSettings, httpClient, sendNotification, tokenGeminiHelper)
        {
            _mockResponse = null;
            _mockIsExceeded = false;
        }

        public void SetupGetMediaEffectSummaryResult(MediaEffectResponse? response, bool isExceeded)
        {
            _mockResponse = response;
            _mockIsExceeded = isExceeded;
        }

        protected new async Task<(MediaEffectResponse?, bool)> GetMediaEffectSummary(MediaEffectPromptCommand command, Guid userId)
        {
            await Task.CompletedTask; // Simulate async operation
            return (_mockResponse, _mockIsExceeded);
        }
    }
}