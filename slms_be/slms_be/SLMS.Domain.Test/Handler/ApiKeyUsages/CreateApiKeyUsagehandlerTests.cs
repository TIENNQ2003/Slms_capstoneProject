using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Handler.ApiKeyUsages;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeyUsages
{
    [TestFixture]
    public class CreateApiKeyUsageHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private CreateApiKeyUsageHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();

            _handler = new CreateApiKeyUsageHandler(_unitOfWorkMock.Object, _httpContextAccessorMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn401_WhenUserIsNotAuthenticated()
        {
            // Arrange
            _httpContextAccessorMock.Setup(x => x.HttpContext!.User!.FindFirst(It.IsAny<string>())).Returns((Claim)null!);

            var command = new CreateApiKeyUsageCommand
            {
                ApiKeyId = Guid.NewGuid(),
                Endpoint = "/test",
                UsedUnit = 10
            };
            // HttpContextAccessor KHÔNG chứa thông tin user (mô phỏng chưa đăng nhập)
            var emptyContextAccessor = new Mock<IHttpContextAccessor>();
            emptyContextAccessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity()) // No claims
            });
            var handlerWithNoUser = new CreateApiKeyUsageHandler(
               _unitOfWorkMock.Object,
               emptyContextAccessor.Object
           );
            // Act
            var result = await handlerWithNoUser.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Người dùng không hợp lệ hoặc chưa đăng nhập.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new CreateApiKeyUsageCommand
            {
                ApiKeyId = Guid.NewGuid(),
                Endpoint = "/api/data",
                UsedUnit = 5
            };

            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable())
                .Returns(new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable());

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Api không tồn tại.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenUsageIsCreatedSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var apiKeyId = Guid.NewGuid();

            var command = new CreateApiKeyUsageCommand
            {
                ApiKeyId = apiKeyId,
                Endpoint = "/api/test",
                UsedUnit = 10
            };

            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys> { new SLMS.Entity.EntityModel.ApiKeys { Id = apiKeyId } }.AsQueryable();

            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Returns(apiKeys);
            _unitOfWorkMock.Setup(x => x.ApiKeyUsage.Insert(It.IsAny<SLMS.Entity.EntityModel.ApiKeyUsages>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Thêm thành công.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new CreateApiKeyUsageCommand
            {
                ApiKeyId = Guid.NewGuid(),
                Endpoint = "/api/fail",
                UsedUnit = 99
            };

            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Throws(new Exception("Lỗi DB"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi tạo mới API Usage.", result.Message);
            Assert.IsTrue(result.Data.ToString().Contains("Lỗi DB"));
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
                User = principal
            };
            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }
    }
}
