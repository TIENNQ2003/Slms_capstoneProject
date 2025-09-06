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
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    internal class DeleteApiKeyHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private DeleteApiKeyHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings());

            _handler = new DeleteApiKeyHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object
            );
        }
        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotLoggedIn()
        {
            // Arrange
            var command = new DeleteApiKeysCommand { Id = Guid.NewGuid() };

            // Mô phỏng HttpContext không có thông tin user
            var context = new DefaultHttpContext
            {
                User = new System.Security.Claims.ClaimsPrincipal(
                    new System.Security.Claims.ClaimsIdentity()
                )
            };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);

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
            var nonAdminUserId = Guid.NewGuid();
            var nonAdminUser = new Users
            {
                Id = nonAdminUserId,
                IsAdmin = false
            };

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users> { nonAdminUser }.AsQueryable());

            // Tạo HttpContext có userId
            var claims = new List<System.Security.Claims.Claim>
    {
        new System.Security.Claims.Claim("userId", nonAdminUserId.ToString())
    };
            var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);

            var command = new DeleteApiKeysCommand { Id = Guid.NewGuid() };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không có quyền truy cập.", result.Message);
        }


        [Test]
        public async Task Handle_ShouldReturn201_WhenApiKeyExistsAndDeleted()
        {
            var nonAdminUserId = Guid.NewGuid();
            var nonAdminUser = new Users
            {
                Id = nonAdminUserId,
                IsAdmin = true
            };

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users> { nonAdminUser }.AsQueryable());

            // Tạo HttpContext có userId
            var claims = new List<System.Security.Claims.Claim>
    {
        new System.Security.Claims.Claim("userId", nonAdminUserId.ToString())
    };
            var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys { Id = Guid.NewGuid() };
            var command = new DeleteApiKeysCommand { Id = apiKey.Id };

            var mockQueryable = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockQueryable); 
            _unitOfWorkMock.Setup(u => u.ApiKey.Remove(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("201", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            var nonAdminUserId = Guid.NewGuid();
            var nonAdminUser = new Users
            {
                Id = nonAdminUserId,
                IsAdmin = true
            };

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users> { nonAdminUser }.AsQueryable());

            // Tạo HttpContext có userId
            var claims = new List<System.Security.Claims.Claim>
    {
        new System.Security.Claims.Claim("userId", nonAdminUserId.ToString())
    };
            var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);
            // Arrange
            var command = new DeleteApiKeysCommand { Id = Guid.NewGuid() };
            var mockQueryable = new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockQueryable);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Api không tồn tại.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionOccurs()
        {
            var nonAdminUserId = Guid.NewGuid();
            var nonAdminUser = new Users
            {
                Id = nonAdminUserId,
                IsAdmin = true
            };

            _unitOfWorkMock.Setup(u => u.User.GetQueryable())
                .Returns(new List<Users> { nonAdminUser }.AsQueryable());

            // Tạo HttpContext có userId
            var claims = new List<System.Security.Claims.Claim>
    {
        new System.Security.Claims.Claim("userId", nonAdminUserId.ToString())
    };
            var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(context);
            // Arrange
            var command = new DeleteApiKeysCommand { Id = Guid.NewGuid() };
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Throws(new Exception("DB error"));
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi xóa API.", result.Message);
            Assert.That(result.Data.ToString(), Does.Contain("DB"));
        }
    }
}
