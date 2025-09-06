using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Kafka;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    public class CheckApiKeyStatusHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private Mock<IOptions<KafkaSettingsViewModel>> _kafkaSettingsMock;
        private Mock<IEventBusProducerService> _kafkaProducerMock;
        private CheckApiKeyStatusHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _httpContextAccessorMock.Setup(a => a.HttpContext.User)
                .Returns(new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "mock-user-id")
                })));

            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings());

            _kafkaSettingsMock = new Mock<IOptions<KafkaSettingsViewModel>>();
            _kafkaSettingsMock.Setup(x => x.Value).Returns(new KafkaSettingsViewModel
            {
                CheckApiKeyStatus = "check-api-status-topic"
            });

            _kafkaProducerMock = new Mock<IEventBusProducerService>();

            _handler = new CheckApiKeyStatusHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object,
                _kafkaSettingsMock.Object,
                _kafkaProducerMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldPublishKafkaMessage_AndReturnAcceptedResponse()
        {
            // Arrange
            var request = new CheckApiKeyStatusCommand
            {
                Id = Guid.NewGuid()
            };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            _kafkaProducerMock.Verify(x =>
                x.PublishRoundRobinAsync(
                    "check-api-status-topic",
                    It.Is<string>(msg => msg.Contains(request.Id.ToString()))
                ), Times.Once);

            Assert.IsNotNull(response);
            Assert.AreEqual("202", response.StatusCode);
            Assert.AreEqual("Yêu cầu kiểm tra API đang được xử lý...", response.Message);
            Assert.IsNotNull(response.Data);

            var requestId = response.Data.GetType().GetProperty("RequestId")?.GetValue(response.Data)?.ToString();
            Assert.IsTrue(Guid.TryParse(requestId, out _));
        }
        [Test]
        public async Task Handle_ShouldReturn500_WhenKafkaThrowsException()
        {
            // Arrange
            var request = new CheckApiKeyStatusCommand
            {
                Id = Guid.NewGuid()
            };

            _kafkaProducerMock.Setup(x =>
                x.PublishRoundRobinAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>())
                ).ThrowsAsync(new Exception("Kafka unavailable"));

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("500", response.StatusCode);
            Assert.AreEqual("Đã xảy ra lỗi khi gửi yêu cầu kiểm tra API.", response.Message);
            Assert.IsTrue(response.Data.ToString().Contains("Kafka unavailable"));
        }
    }
}
