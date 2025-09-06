using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.ApiKeys;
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
    public class GetApiKeyByIdHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private GetApiKeyByIdHandler _handler;

        private Guid _testApiKeyId;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(new ApiKeyApiSettings());

            _handler = new GetApiKeyByIdHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeyApiSettingsMock.Object
            );

            _testApiKeyId = Guid.NewGuid();
        }

        [Test]
        public async Task Handle_ShouldReturnApiKey_WhenApiKeyExists()
        {
            // Arrange
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys
            {
                Id = _testApiKeyId,
                Platform = "YouTube",
                Type = ApiKeyType.Request,
                ApiKey = "abc123",
                QuotaLimit = 100,
                QuotaUsed = 50,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                Status = ApikeyStatus.OK,
                ApiKeyUsages = new List<SLMS.Entity.EntityModel.ApiKeyUsages>
                {
                    new SLMS.Entity.EntityModel.ApiKeyUsages
                    {
                        Endpoint = "/get/posts",
                        UsedUnit = 10,
                        CreatedDate = DateTime.UtcNow.AddDays(-1),
                        UpdatedDate = DateTime.UtcNow
                    }
                }
            };

            var mockApiKeys = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockApiKeys);

            var request = new GetApiKeysByIdCommand { Id = _testApiKeyId };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("200", response.StatusCode);
            Assert.AreEqual("Lấy thành công.", response.Message);

            var result = response.Data as GetApiKeyByIdViewModel;
            Assert.IsNotNull(result);
            Assert.AreEqual(apiKey.Id, result.Id);
            Assert.AreEqual(50, result.QuotaUsed);
            Assert.AreEqual(100, result.QuotaLimit);
            Assert.AreEqual(50, (int)result.CurrentUsage);
            Assert.AreEqual(1, result.ApiKeyUsages.Count);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            // Arrange
            var mockApiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockApiKeys);

            var request = new GetApiKeysByIdCommand { Id = _testApiKeyId };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("404", response.StatusCode);
            Assert.AreEqual("Api không tồn tại.", response.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Throws(new Exception("Database failure"));

            var request = new GetApiKeysByIdCommand { Id = _testApiKeyId };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("500", response.StatusCode);
            Assert.AreEqual("Đã xảy ra lỗi khi tìm API.", response.Message);
            Assert.IsTrue(response.Data.ToString().Contains("Database failure"));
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
