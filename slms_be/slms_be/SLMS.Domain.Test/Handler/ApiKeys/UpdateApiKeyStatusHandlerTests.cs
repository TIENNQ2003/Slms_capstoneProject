using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using MockQueryable.Moq;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    public class UpdateApiKeyStatusHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private UpdateApiKeyStatusHandler _handler;

        private Guid _testApiKeyId;

        [SetUp]
        public void SetUp()
        {
            _testApiKeyId = Guid.NewGuid();

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings());

            _handler = new UpdateApiKeyStatusHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeyApiSettingsMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenUpdateIsSuccessful()
        {
            // Arrange
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys
            {
                Id = _testApiKeyId,
                Status = ApikeyStatus.Exceeded,
                IsActive = true
            };

            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var command = new UpdateApiKeyStatusCommand
            {
                Id = _testApiKeyId,
                Status = ApikeyStatus.OK
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Cập nhật thành công.", result.Message);
            var updated = result.Data as SLMS.Entity.EntityModel.ApiKeys;
            Assert.IsNotNull(updated);
            Assert.AreEqual(ApikeyStatus.OK, updated.Status);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            // Arrange
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            var command = new UpdateApiKeyStatusCommand
            {
                Id = _testApiKeyId,
                Status = ApikeyStatus.OK
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Api không tồn tại.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Throws(new Exception("DB error"));

            var command = new UpdateApiKeyStatusCommand
            {
                Id = _testApiKeyId,
                Status = ApikeyStatus.OK
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi cập nhật API.", result.Message);
            Assert.IsTrue(result.Data.ToString().Contains("DB error"));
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
    }
}
