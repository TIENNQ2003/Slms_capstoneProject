using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.Tests.Helper.FaceBook;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Objects
{
    [TestFixture]
    public class UpdateObjectHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<TiktokApiSettings>> _tiktokApiSettingsMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private UpdateObjectHandler _handler;
        private Guid _testUserId;
        private Guid _testObjectId;
        private ApiKeyApiSettings _apiKeyApiSettings;
        private TiktokApiSettings _tiktokApiSettings;

        [SetUp]
        public void SetUp()
        {
            // Init mocks
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _apiKeyApiSettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _tiktokApiSettingsMock = new Mock<IOptions<TiktokApiSettings>>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();

            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);

            _testUserId = Guid.Parse("27B8D3D4-56BF-4B12-5F8C-08DDB24198AF");
            _testObjectId = Guid.NewGuid();

            var claims = new List<Claim>
            {
                new Claim("userId", _testUserId.ToString())
            };

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            _apiKeyApiSettings = new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            };
            _tiktokApiSettings = new TiktokApiSettings
            {
                HostForSearch = "tiktok-api23.p.rapidapi.com",
                Key = "mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q=="
            };

            _apiKeyApiSettingsMock.Setup(x => x.Value).Returns(_apiKeyApiSettings);
            _tiktokApiSettingsMock.Setup(x => x.Value).Returns(_tiktokApiSettings);

            // Khởi tạo handler
            _handler = new UpdateObjectHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeyApiSettingsMock.Object,
                _tiktokApiSettingsMock.Object,
                _httpClient);
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient?.Dispose();
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenObjectDoesNotExist()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Non-existing Object",
                Url = "https://www.tiktok.com/@test",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Mock object doesn't exist
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Đối tượng không tồn tại", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        //[Test]
        //public async Task Handle_ShouldReturnSuccess_WhenUpdateTiktokObjectSuccessfully()
        //{
        //    // Arrange
        //    var command = new UpdateObjectCommand
        //    {
        //        Id = _testObjectId,
        //        Name = "Updated TikTok Object",
        //        Url = "https://www.tiktok.com/@huanaivideo",
        //        ObjectPlatform = Platform.Tiktok,
        //        Type = "User",
        //        IsActive = true,
        //        CreatedDate = DateTime.Now,
        //        SecObjectId = "NEW_SEC_ID" // quan trọng để không bị null
        //    };

        //    var existingObject = new SLMS.Entity.EntityModel.Objects
        //    {
        //        Id = _testObjectId,
        //        Name = "Original TikTok Object",
        //        Url = "https://www.tiktok.com/@original_user",
        //        ObjectPlatform = Platform.Tiktok,
        //        Type = "User",
        //        UserId = _testUserId,
        //        IsActive = true,
        //        SecObjectId = "OLD_SEC_ID"
        //    };

        //    SetupMockForObjectExists();
        //    SetupMockForObjectUpdate(existingObject);
        //    SetupMockForTiktokApiKey();

        //    _httpMessageHandlerMock
        //        .Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>())
        //        .ReturnsAsync(new HttpResponseMessage
        //        {
        //            StatusCode = System.Net.HttpStatusCode.OK,
        //            Content = new StringContent(@"{ ""userInfo"": { ""user"": { ""secUid"": ""NEW_SEC_ID"" } } }")
        //        });

        //    _unitOfWorkMock
        //        .Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
        //        .ReturnsAsync(1);

        //    // Act
        //    var result = await _handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    Assert.AreEqual("200", result.StatusCode);
        //    Assert.AreEqual("Cập nhật thành công", result.Message);
        //    Assert.AreEqual(command, result.Data);

        //    _unitOfWorkMock.Verify(u => u.Object.Update(It.Is<SLMS.Entity.EntityModel.Objects>(o =>
        //        o.Id == _testObjectId &&
        //        o.Name == command.Name &&
        //        o.Url == command.Url &&
        //        o.SecObjectId == "NEW_SEC_ID")), Times.Once);
        //}

        [Test]
        public async Task Handle_ShouldReturnSuccess_WhenUpdateTiktokObjectSuccessfully()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Updated TikTok Object",
                Url = "https://www.tiktok.com/@huanaivideo",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now,
                SecObjectId = "NEW_SEC_ID"
            };

            var existingObject = new SLMS.Entity.EntityModel.Objects
            {
                Id = _testObjectId,
                Name = "Original TikTok Object",
                Url = "https://www.tiktok.com/@original_user",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                UserId = _testUserId,
                IsActive = true,
                SecObjectId = "OLD_SEC_ID"
            };

            // Mock API key
            var validApiKey = "mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q==";
            var encryptedKey = EncryptionHelper.Encrypt(validApiKey, _apiKeyApiSettings.Key, _apiKeyApiSettings.IV);
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>
    {
        new SLMS.Entity.EntityModel.ApiKeys
        {
            ApiKey = encryptedKey,
            Status = ApikeyStatus.OK,
            Note = "Tiktok scraper",
            ExpiresAt = DateTime.Now.AddDays(1),
            QuotaUsed = 0
        }
    }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));

            SetupMockForObjectExists();
            SetupMockForObjectUpdate(existingObject);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Headers.Contains("x-rapidapi-key") &&
                        req.Headers.GetValues("x-rapidapi-key").First() == validApiKey),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent(@"{ ""userInfo"": { ""user"": { ""secUid"": ""NEW_SEC_ID"" } } }")
                });

            _unitOfWorkMock
                .Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Cập nhật thành công", result.Message);
            Assert.AreEqual(command, result.Data);

            _unitOfWorkMock.Verify(u => u.Object.Update(It.Is<SLMS.Entity.EntityModel.Objects>(o =>
                o.Id == _testObjectId &&
                o.Name == command.Name &&
                o.Url == command.Url &&
                o.SecObjectId == "NEW_SEC_ID")), Times.Once);

            // Verify API key was updated
            _unitOfWorkMock.Verify(u => u.ApiKey.Update(It.Is<SLMS.Entity.EntityModel.ApiKeys>(k =>
                k.QuotaUsed == 1)), Times.Once);
        }
        [Test]
        public async Task Handle_ShouldReturn400_WhenTiktokUrlIsInvalid()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "invalid-tiktok-url",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var existingObject = new SLMS.Entity.EntityModel.Objects
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@original",
                ObjectPlatform = Platform.Tiktok,
                UserId = _testUserId
            };

            SetupMockForObjectExists();
            SetupMockForObjectUpdate(existingObject);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Đường dẫn không hợp lệ", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenTiktokSecurityIdIsNull()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@invalid_user",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var existingObject = new SLMS.Entity.EntityModel.Objects
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@original",
                ObjectPlatform = Platform.Tiktok,
                UserId = _testUserId
            };

            SetupMockForObjectExists();
            SetupMockForObjectUpdate(existingObject);
            SetupMockForTiktokApiKey();

            // Mock TikTok API to return response without secUid
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent(@"{ ""userInfo"": { ""user"": { } } }")
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Đường dẫn không hợp lệ", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        //[Test]
        //public async Task Handle_ShouldReturn422_WhenUpdatedObjectAlreadyExists()
        //{
        //    // Arrange
        //    var command = new UpdateObjectCommand
        //    {
        //        Id = _testObjectId,
        //        Name = "New Name",
        //        Url = "https://www.tiktok.com/@existing_user",
        //        ObjectPlatform = Platform.Tiktok,
        //        Type = "User",
        //        IsActive = true,
        //        CreatedDate = DateTime.Now
        //    };

        //    var existingObject = new SLMS.Entity.EntityModel.Objects
        //    {
        //        Id = _testObjectId,
        //        Name = "Old Name",
        //        Url = "https://www.tiktok.com/@old_user",
        //        ObjectPlatform = Platform.Tiktok,
        //        UserId = _testUserId
        //    };

        //    // Mock object exists by ID
        //    _unitOfWorkMock.Setup(u => u.Object.CheckExist(
        //        It.Is<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(
        //            expr => expr.ToString().Contains("Id")), null))
        //        .ReturnsAsync(true);

        //    // Mock object with new name/url already exists
        //    _unitOfWorkMock.Setup(u => u.Object.CheckExist(
        //        It.Is<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(
        //            expr => expr.ToString().Contains("Name") || expr.ToString().Contains("Url")), null))
        //        .ReturnsAsync(true);

        //    SetupMockForObjectUpdate(existingObject);

        //    // Act
        //    var result = await _handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    Assert.AreEqual("422", result.StatusCode);
        //    Assert.AreEqual("Đối tượng này đã tồn tại", result.Message);
        //    Assert.AreEqual(command, result.Data);
        //}


        //[Test]
        //public async Task Handle_ShouldReturn403_WhenFacebookTokenExpiredAndNoNewToken()
        //{
        //    // Arrange
        //    var command = new UpdateObjectCommand
        //    {
        //        Id = _testObjectId,
        //        Name = "Updated Facebook Object",
        //        Url = "https://www.facebook.com/updated_user",
        //        ObjectPlatform = Platform.Facebook,
        //        Type = "User",
        //        IsActive = true,
        //        CreatedDate = DateTime.Now
        //    };

        //    var existingObject = new SLMS.Entity.EntityModel.Objects
        //    {
        //        Id = _testObjectId,
        //        Url = "https://www.facebook.com/original_user",
        //        ObjectPlatform = Platform.Facebook,
        //        UserId = _testUserId
        //    };

        //    SetupMockForObjectExists();
        //    SetupMockForObjectUpdate(existingObject);
        //    SetupMockForFacebookTokens();

        //    // Mock Facebook API error (token expired)
        //    var errorResponse = new JObject
        //    {
        //        ["error"] = new JObject
        //        {
        //            ["code"] = "190",
        //            ["error_subcode"] = "490"
        //        }
        //    };

        //    _httpMessageHandlerMock.Protected()
        //        .Setup<Task<HttpResponseMessage>>("SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>())
        //        .ReturnsAsync(new HttpResponseMessage
        //        {
        //            StatusCode = System.Net.HttpStatusCode.BadRequest,
        //            Content = new StringContent(errorResponse.ToString())
        //        });

        //    // Mock GetNewActiveAccessTokenAsync returns null
        //    FacebookHelper.GetNewActiveAccessTokenAsync = (u, t) => Task.FromResult<FacebookAccessTokens?>(null);

        //    // Act
        //    var result = await _handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    Assert.AreEqual("403", result.StatusCode);
        //    StringAssert.Contains("Không có token mới để thử lại", result.Message);
        //}

        [Test]
        public async Task Handle_ShouldReturn400_WhenCommitFails()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@test",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var existingObject = new SLMS.Entity.EntityModel.Objects
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@test",
                ObjectPlatform = Platform.Tiktok,
                UserId = _testUserId
            };

            SetupMockForObjectExists();
            SetupMockForObjectUpdate(existingObject);

            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Cập nhật thất bại", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionIsThrown()
        {
            // Arrange
            var command = new UpdateObjectCommand
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://www.tiktok.com/@test",
                ObjectPlatform = Platform.Tiktok,
                Type = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .Throws(new Exception("Database connection failed"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.IsTrue(result.Message.Contains("Đã xảy ra lỗi hệ thống"));
            Assert.IsTrue(result.Message.Contains("Database connection failed"));
            Assert.AreEqual(command, result.Data);
        }


        #region Helper Methods

        private void SetupMockForObjectExists()
        {
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(true);
        }

        private void SetupMockForObjectUpdate(SLMS.Entity.EntityModel.Objects existingObject)
        {
            _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId,null))
                .ReturnsAsync(existingObject);

            _unitOfWorkMock.Setup(u => u.Object.Update(It.IsAny<SLMS.Entity.EntityModel.Objects>()));
        }

        private void SetupMockForFacebookTokens()
        {
            var facebookTokens = new List<FacebookAccessTokens>
            {
                new FacebookAccessTokens
                {
                    AccessToken = "valid_token",
                    IsActive = true
                }
            }.AsQueryable();

            _unitOfWorkMock.Setup(u => u.FacebookAccessToken.FindAll(
                It.IsAny<Expression<Func<FacebookAccessTokens, bool>>>()))
                .Returns(facebookTokens.BuildMock());
        }

        private void SetupMockForTiktokApiKey()
        {
            var encryptedKey = "mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q==";
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>
            {
                new SLMS.Entity.EntityModel.ApiKeys
                {
                    ApiKey = encryptedKey,
                    Status = ApikeyStatus.OK,
                    Note = "Tiktok scrapper",
                    ExpiresAt = DateTime.Now.AddDays(1),
                    QuotaUsed = 0
                }
            }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
        }

        #endregion
    }
}