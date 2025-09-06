using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Handler.Posts;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]

    public class ListingApiKeyUserHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private ListingApiKeyUserHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();

            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            _handler = new ListingApiKeyUserHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturnPagedApiKeys_WhenDataExists()
        {
            // Arrange
            var apiKeyId = Guid.NewGuid();

            var data = new List<SLMS.Entity.EntityModel.ApiKeys>
            {
                new SLMS.Entity.EntityModel.ApiKeys
                {
                    Id = apiKeyId,
                    ApiKey = EncryptionHelper.Encrypt("abcde","u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1" , "a1b2c3d4e5f6g7a8"),
                    Platform = "YouTube",
                    Type = Entity.EntityModel.ApiKeyType.Request,
                    IsActive = true,
                    QuotaUsed = 100,
                    QuotaLimit = 1000,
                    CreatedDate = DateTime.Now
                }
            }.AsQueryable();

            var mockData = data.BuildMock().AsQueryable();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockData);

            var request = new GetApiKeyUserPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        [Test]
        public async Task Handle_WithPlatformFiltered_ReturnsApiWithCorrectPlatform()
        {
            var apiKeyId = Guid.NewGuid();

            var data = new List<SLMS.Entity.EntityModel.ApiKeys>
            {
                new SLMS.Entity.EntityModel.ApiKeys
                {
                    Id = apiKeyId,
                    ApiKey = EncryptionHelper.Encrypt("abcde", "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", "a1b2c3d4e5f6g7a8"),
                    Platform = "YouTube",
                    Type = Entity.EntityModel.ApiKeyType.Request,
                    IsActive = true,
                    QuotaUsed = 100,
                    QuotaLimit = 1000,
                    CreatedDate = DateTime.Now
                }
            }.AsQueryable();

            var mockData = data.BuildMock().AsQueryable();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockData);

            var request = new GetApiKeyUserPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                Platform = "YouTube"
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("YouTube", result.Items.First().Platform);
            Assert.AreEqual("abcde", result.Items.First().ApiKey);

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
