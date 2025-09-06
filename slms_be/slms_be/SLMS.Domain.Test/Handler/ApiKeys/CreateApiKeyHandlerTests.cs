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
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    internal class CreateApiKeyHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private CreateApiKeyHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();

            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });
            _handler = new CreateApiKeyHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenValidRequest()
        {
            var currentUserId = _httpContextAccessorMock.Object.HttpContext.User
    .FindFirst("userId")?.Value;

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users>
                {
        new Users
        {
            Id = Guid.Parse(currentUserId),
            IsAdmin = true // hoặc false tùy test
        }
                }.AsQueryable());
            // Arrange
            var command = new CreateApiKeysCommand
            {
                ApiKey = "1kr10r3krmi3t4o4k0gm4",
                QuotaLimit = 100,
                Platform = "Facebook",
                Type = ApiKeyType.Request,
                Note = "Test",
                PaymentLink = "http://payment",
                UsageLink = "http://usage",
                ResetCycle = ApiKeyResetCycle.daily,
                CreatedDate = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(10)
            };

            _unitOfWorkMock.Setup(u => u.ApiKey.Insert(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Tạo thành công.", result.Message);
            Assert.IsNotNull(result.Data);
        }

        [TestCase(0, 10)]
        [TestCase(100, 0)]
        [TestCase(int.MaxValue + 0L, 10)] // long literal
        [TestCase(100, int.MaxValue + 0L)]
        public async Task Handle_ShouldReturn400_WhenInvalidQuotaValues(long quotaLimit, long quotaUsed)
        {
            var command = new CreateApiKeysCommand
            {
                ApiKey = "test-key",
                QuotaLimit = (int)Math.Min(quotaLimit, int.MaxValue),
                QuotaUsed = (int)Math.Min(quotaUsed, int.MaxValue),
                ExpiresAt = DateTime.Now.AddDays(1),
                CreatedDate = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Vui lòng nhập đúng định dạng.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            var currentUserId = _httpContextAccessorMock.Object.HttpContext.User
    .FindFirst("userId")?.Value;

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users>
                {
        new Users
        {
            Id = Guid.Parse(currentUserId),
            IsAdmin = true // hoặc false tùy test
        }
                }.AsQueryable());
            var command = new CreateApiKeysCommand
            {
                ApiKey = "test-key",
                QuotaLimit = 100,
                QuotaUsed = 1,
                Platform = "Facebook",
                Type = ApiKeyType.Request,
                ResetCycle = ApiKeyResetCycle.daily,
                CreatedDate = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(10)
            };

            _unitOfWorkMock.Setup(u => u.ApiKey.Insert(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>())).Throws(new Exception("Unexpected error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi tạo API.", result.Message);
            Assert.That(result.Data.ToString(), Does.Contain("Unexpected"));
        }

        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotLogged()
        {
            // Arrange
            var command = new CreateApiKeysCommand
            {
                ApiKey = "test-key",
                QuotaLimit = 100,
                QuotaUsed = 1,
                Platform = "Facebook",
                Type = ApiKeyType.Request,
                ResetCycle = ApiKeyResetCycle.daily,
                CreatedDate = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(10)
            };

            // HttpContextAccessor KHÔNG chứa thông tin user (mô phỏng chưa đăng nhập)
            var emptyContextAccessor = new Mock<IHttpContextAccessor>();
            emptyContextAccessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity()) // No claims
            });

            var handlerWithNoUser = new CreateApiKeyHandler(
                _unitOfWorkMock.Object,
                emptyContextAccessor.Object,
                _apiKeySettingsMock.Object
            );

            var result = await handlerWithNoUser.Handle(command, CancellationToken.None);
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không hợp lệ hoặc chưa đăng nhập.", result.Message);
        }
        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotAdmin()
        {
            // Arrange
            var nonAdminUserId = Guid.NewGuid();
            var nonAdminUser = new Users
            {
                Id = nonAdminUserId,
                IsAdmin = false
            };

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users> { nonAdminUser }.AsQueryable());

            var claims = new List<Claim> { new Claim("userId", nonAdminUserId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);

            var command = new CreateApiKeysCommand
            {
                ApiKey = "test-key",
                QuotaLimit = 100,
                QuotaUsed = 1,
                Platform = "Facebook",
                Type = ApiKeyType.Request,
                ResetCycle = ApiKeyResetCycle.daily,
                CreatedDate = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(10)
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không có quyền truy cập.", result.Message);
        }
        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor()
        {
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim>
                {
                    new Claim("userId", userId)
                };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext
            {
                User = principal,
            };
            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }
    }
}
