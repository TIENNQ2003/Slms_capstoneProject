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
using MockQueryable.Moq;

namespace SLMS.Domain.Tests.Handler.ApiKeys
{
    [TestFixture]
    internal class UpdateQuotaLimitHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<IOptions<ApiKeyApiSettings>> _apiKeySettingsMock;
        private UpdateQuotaLimitHandler _handler;
        private Guid _apiKeyId;

        [SetUp]
        public void Setup()
        {
            _apiKeyId = Guid.NewGuid();

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();

            _apiKeySettingsMock = new Mock<IOptions<ApiKeyApiSettings>>();
            _apiKeySettingsMock.Setup(opt => opt.Value).Returns(new ApiKeyApiSettings
            {
                Key = "u7x6v9t3p1a0b4d8r5d2m6w3y9n0c7z1", // mock key
                IV = "a1b2c3d4e5f6g7a8"  // mock IV
            });

            _handler = new UpdateQuotaLimitHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _apiKeySettingsMock.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenValidRequest()
        {
            // Arrange
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys { Id = _apiKeyId, IsActive = true };

            var mockData = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Returns(mockData);
            _unitOfWorkMock.Setup(x => x.ApiKey.Update(It.IsAny<SLMS.Entity.EntityModel.ApiKeys>()));
            _unitOfWorkMock.Setup(x => x.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 1000,
                QuotaUsed = 100,
                LastCheckedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(10)
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Cập nhật thành công.", result.Message);
        }

        [TestCase(0, 10)]
        [TestCase(100, -1)]
        public async Task Handle_ShouldReturn400_WhenInvalidQuotaValues(int quotaLimit, int quotaUsed)
        {
            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = quotaLimit,
                QuotaUsed = quotaUsed,
                ExpiresAt = DateTime.Now.AddDays(5),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExpiresAtInPast()
        {
            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 1000,
                QuotaUsed = 100,
                ExpiresAt = DateTime.Now.AddDays(-1),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
        }
        [Test]
        public async Task Handle_ShouldReturn400_WhenApiKeyNull()
        {
            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                QuotaLimit = 1000,
                QuotaUsed = 100,
                ExpiresAt = DateTime.Now.AddDays(-1),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Vui lòng điền mã API.", result.Message);
        }
        [Test]
        public async Task Handle_ShouldReturn500_WhenLastCheckedAfterExpiresAt()
        {
            var now = DateTime.Now;
            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 1000,
                QuotaUsed = 100,
                ExpiresAt = now,
                LastCheckedAt = now.AddDays(1)
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenQuotaUsedExceedsLimit()
        {
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys { Id = _apiKeyId };

            var mockData = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Returns(mockData);

            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 100,
                QuotaUsed = 200,
                ExpiresAt = DateTime.Now.AddDays(5),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Quota đã sử dụng không được vượt quá quota giới hạn.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            var mockData = new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Returns(mockData);

            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 100,
                QuotaUsed = 50,
                ExpiresAt = DateTime.Now.AddDays(5),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Api không tồn tại.", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            _unitOfWorkMock.Setup(x => x.ApiKey.GetQueryable()).Throws(new Exception("Unexpected"));

            var command = new UpdateQuotaLimitCommand
            {
                Id = _apiKeyId,
                ApiKey = "12f3fefewwvvsvvf",
                QuotaLimit = 100,
                QuotaUsed = 50,
                ExpiresAt = DateTime.Now.AddDays(5),
                LastCheckedAt = DateTime.Now
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi cập nhật API.", result.Message);
            Assert.That(result.Data.ToString(), Does.Contain("Unexpected"));
        }
    }
}
