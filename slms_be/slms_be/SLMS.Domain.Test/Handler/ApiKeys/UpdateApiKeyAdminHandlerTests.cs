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

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    internal class UpdateApiKeyAdminHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private UpdateApiKeyAdminHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            _handler = new UpdateApiKeyAdminHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object
            );
        }

        private void SetupHttpContextWithUser(Guid? userId)
        {
            ClaimsPrincipal principal;
            if (userId.HasValue)
            {
                var claims = new List<Claim> { new Claim("userId", userId.ToString()) };
                principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
            }
            else
            {
                principal = new ClaimsPrincipal(new ClaimsIdentity());
            }

            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);
        }

        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotLoggedIn()
        {
            // Arrange
            SetupHttpContextWithUser(null);
            var command = new UpdateApiKeyAdminCommand { Id = Guid.NewGuid(), ApiKey = "abc" };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không hợp lệ hoặc chưa đăng nhập.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotAdmin()
        {
            // Arrange
            var userId = Guid.NewGuid();
            SetupHttpContextWithUser(userId);
            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users>
                {
                    new Users { Id = userId, IsAdmin = false }
                }.AsQueryable());

            var command = new UpdateApiKeyAdminCommand { Id = Guid.NewGuid(), ApiKey = "abc" };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không có quyền truy cập.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            SetupHttpContextWithUser(userId);
            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users>
                {
                    new Users { Id = userId, IsAdmin = true }
                }.AsQueryable());

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable());

            var command = new UpdateApiKeyAdminCommand { Id = Guid.NewGuid(), ApiKey = "abc" };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Api không tồn tại", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenUpdateSuccessful()
        {
            // Arrange
            var userId = Guid.NewGuid();
            SetupHttpContextWithUser(userId);
            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users>
                {
                    new Users { Id = userId, IsAdmin = true }
                }.AsQueryable());

            var apiKeyEntity = new SLMS.Entity.EntityModel.ApiKeys
            {
                Id = Guid.NewGuid(),
                IsActive = true
            };

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(new List<SLMS.Entity.EntityModel.ApiKeys> { apiKeyEntity }.AsQueryable());

            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var command = new UpdateApiKeyAdminCommand
            {
                Id = apiKeyEntity.Id,
                ApiKey = "abc",
                Platform = "Test",
                Type = ApiKeyType.Request,
                QuotaLimit = 100,
                QuotaUsed = 10,
                ExpiresAt = DateTime.Now.AddDays(30),
                ResetCycle = ApiKeyResetCycle.daily,
                Note = "Test note",
                PaymentLink = "paylink",
                UsageLink = "usagelink"
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Cập nhật thành công", result.Message);
            Assert.IsInstanceOf<SLMS.Entity.EntityModel.ApiKeys>(result.Data);
        }
    }
}
