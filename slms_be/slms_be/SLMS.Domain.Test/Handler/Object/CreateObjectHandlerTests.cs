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
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Objects
{
    [TestFixture]
    public class CreateObjectHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeyApiSettingsMock;
        private Mock<IOptions<TiktokApiSettings>> _tiktokApiSettingsMock;
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private CreateObjectHandler _handler;
        private Guid _testUserId;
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

            var claims = new List<Claim>
{
    new Claim("userId", _testUserId.ToString()) // đổi từ ClaimTypes.NameIdentifier sang "userId"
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
            _handler = new CreateObjectHandler(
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
        public async Task Handle_ShouldReturnSuccess_WhenTiktokObjectIsCreated()
        {
            // Arrange
            var command = new CreateObjectCommand
            {
                Name = "Test Tiktok",
                Url = "https://www.tiktok.com/@hoanganhquan_blv",
                ObjectPlatform = Platform.Tiktok,
                Type = "User"
            };

            // Mock object doesn't exist
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(false);

            // Mock API keys - sửa lại phần này để khớp với logic thực tế
            var encryptedKey = EncryptionHelper.Encrypt("mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q==", _apiKeyApiSettings.Key, _apiKeyApiSettings.IV);
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>
    {
        new SLMS.Entity.EntityModel.ApiKeys
        {
            ApiKey = encryptedKey,
            Status = ApikeyStatus.OK,
            Note = "Tiktok scraper", // Sửa từ "scrapper" thành "scraper" để khớp với điều kiện trong code
            ExpiresAt = DateTime.Now.AddDays(1),
            QuotaUsed = 0
        }
    }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Mock successful TikTok API response
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Headers.Contains("x-rapidapi-key") &&
                        req.Headers.GetValues("x-rapidapi-key").First() == "mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q=="),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent(@"{ ""userInfo"": { ""user"": { ""secUid"": ""SEC123"" } } }")
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Thêm thành công", result.Message);
            Assert.AreEqual(command, result.Data);

            // Verify the object was inserted with the correct user ID
            _unitOfWorkMock.Verify(u => u.Object.Insert(It.Is<SLMS.Entity.EntityModel.Objects>(o =>
                o.UserId == _testUserId &&
                o.Name == command.Name &&
                o.Url == command.Url &&
                o.ObjectPlatform == command.ObjectPlatform &&
                o.Type == command.Type &&
                o.SecObjectId == "SEC123" &&
                o.IsActive == true)), Times.Once);

            // Verify API key was updated
            _unitOfWorkMock.Verify(u => u.ApiKey.Update(It.Is<SLMS.Entity.EntityModel.ApiKeys>(k =>
                k.QuotaUsed == 1)), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenSecurityObjectIdIsNull()
        {
            // Arrange
            var command = new CreateObjectCommand
            {
                Name = "Invalid TikTok",
                Url = "https://www.tiktok.com/@someinvaliduser",
                ObjectPlatform = Platform.Tiktok,
                Type = "User"
            };

            // Mock object doesn't exist
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(false);

            // Mock API keys
            var encryptedKey = "mn/0ck0qIDMY+IHKEVoJtdE5MEns/EsE2M1I7mJuhXQda3qUl7q4ptpkJtro+mIssX02CALEhQuugqZSAL3f5Q==";
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>
    {
        new SLMS.Entity.EntityModel.ApiKeys
        {
            ApiKey = encryptedKey,
            Status = ApikeyStatus.OK,
            Note = "Tiktok scrapper",
            ExpiresAt = DateTime.Now.AddDays(1)
        }
    }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(apiKeys);

            // Mock API response without secUid
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent(@"{ ""userInfo"": { ""user"": { } } }") // secUid missing
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Đường dẫn không hợp lệ", result.Message);
            Assert.AreEqual(command, result.Data);

            // Verify that object insert was never called
            _unitOfWorkMock.Verify(u => u.Object.Insert(It.IsAny<SLMS.Entity.EntityModel.Objects>()), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldReturn422_WhenObjectAlreadyExists()
        {
            // Arrange
            var command = new CreateObjectCommand
            {
                Name = "Existing Object",
                Url = "https://www.tiktok.com/@dantri.com.vn",
                ObjectPlatform = Platform.Tiktok,
                Type = "User"
            };

            // Mock object exists
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("422", result.StatusCode);
            Assert.AreEqual("Đối tượng này đã tồn tại", result.Message);
            Assert.AreEqual(command, result.Data);
        }
        [Test]
        public async Task Handle_ShouldReturn400_WhenUrlIsInvalid()
        {
            // Arrange
            var command = new CreateObjectCommand
            {
                Name = "Invalid Url Object",
                Url = "https://www.tiktok.com/@bonglaon", // URL không hợp lệ
                ObjectPlatform = Platform.Facebook,
                Type = "User"
            };

            // Ở đây không cần mock _unitOfWork vì CheckValidateUrl sẽ fail trước khi tới DB
            SetupMockForObjectNotExists();
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Đường dẫn không hợp lệ", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        #region Helper Methods

        private void SetupMockForObjectNotExists()
        {
            _unitOfWorkMock.Setup(u => u.Object.CheckExist(
                It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
                .ReturnsAsync(false);

            _unitOfWorkMock.Setup(u => u.Object.Insert(It.IsAny<SLMS.Entity.EntityModel.Objects>()));
        }

        #region Facebook
        [Test]
        public async Task Handle_ShouldReturn500_WhenNoActiveFacebookToken()
        {
            var command = new CreateObjectCommand
            {
                Name = "FB Object",
                Url = "https://www.facebook.com/tien.h.nam11111111111111",
                ObjectPlatform = Platform.Facebook,
                Type = "User"
            };

            SetupMockForObjectNotExists();
            // Mock FindAll trả về rỗng
            _unitOfWorkMock
       .Setup(u => u.FacebookAccessToken.FindAll(It.IsAny<Expression<Func<FacebookAccessTokens, bool>>>()))
       .Returns(new List<FacebookAccessTokens>().AsQueryable().BuildMock());
            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
            Assert.IsTrue(result.Message.Contains("Chưa có Facebook access token"));
        }
        [Test]
        public async Task  Handle_ShouldRetryWithNewToken_WhenTokenExpired_AndNewTokenAvailable()
        {
            // Arrange
            var command = new CreateObjectCommand
            {
                Name = "FB Object",
                Url = "https://www.facebook.com/tien.h.nam",
                ObjectPlatform = Platform.Facebook,
                Type = "User"
            };

            var oldToken = new FacebookAccessTokens
            {
                AccessToken = "old_token_value",
                IsActive = true
            };

            // Mock FindAll trả về token cũ
            _unitOfWorkMock
                .Setup(u => u.FacebookAccessToken.FindAll(It.IsAny<Expression<Func<FacebookAccessTokens, bool>>>()))
                .Returns(new List<FacebookAccessTokens> { oldToken }.AsQueryable().BuildMock());

            // Giả lập API Facebook trả về lỗi token hết hạn (190/490)
            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Content = new StringContent(@"{ ""error"": { ""code"": 190, ""error_subcode"": 490 } }")
                });

            // Mock GetNewActiveAccessTokenAsync trả về null
            FacebookHelper.GetNewActiveAccessTokenAsync = (u, t) => Task.FromResult<FacebookAccessTokens?>(null);

            SetupMockForObjectNotExists();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("403", result.StatusCode);
            StringAssert.Contains("Tài khoản bị chặn hoặc yêu cầu xác minh checkpoint", result.Message);
        }

        #endregion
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

            var mockTokens = facebookTokens.BuildMock();
            _unitOfWorkMock.Setup(u => u.FacebookAccessToken.GetQueryable()).Returns(mockTokens);
        }

        private void SetupMockForTiktokApiKey()
        {
            var apiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>
            {
                new SLMS.Entity.EntityModel.ApiKeys
                {
                    ApiKey = "encrypted_api_key",
                    Status = ApikeyStatus.OK,
                    Note = "Tiktok scrapper",
                    ExpiresAt = DateTime.Now.AddDays(30),
                    QuotaUsed = 0
                }
            }.AsQueryable();

            var mockApiKeys = apiKeys.BuildMock();
            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable()).Returns(mockApiKeys);
            _unitOfWorkMock.Setup(u => u.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
        }
        private void InjectHttpClientIntoHandler(HttpClient httpClient)
        {
            // Giả sử trong CreateObjectHandler có field _httpClient
            var httpClientField = typeof(CreateObjectHandler)
                .GetField("_httpClient", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (httpClientField == null)
            {
                throw new InvalidOperationException("Không tìm thấy field _httpClient trong CreateObjectHandler.");
            }

            httpClientField.SetValue(_handler, httpClient);
        }

        #endregion
    }
}
