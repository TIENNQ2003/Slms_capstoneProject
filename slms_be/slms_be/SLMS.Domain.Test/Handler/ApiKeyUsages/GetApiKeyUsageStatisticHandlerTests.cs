using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.Handler.ApiKeyUsages;
using SLMS.Domain.Tests.Helper;
using SLMS.Domain.Tests.Helper.Constant;
using System.Security.Claims;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ApiKeyUsages
{
    [TestFixture]
    internal class GetApiKeyUsageStatisticHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private GetApiKeyUsageStatisticHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = CreateMockHttpContextAccessor();
            _handler = new GetApiKeyUsageStatisticHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object
            );
        }
        [Test]
        public async Task Handle_ShouldReturn200_WhenApiKeyAndUsageExist()
        {
            // Arrange
            var apiKeyId = Guid.NewGuid();
            var apiKey = new SLMS.Entity.EntityModel.ApiKeys
            {
                Id = apiKeyId,
                QuotaLimit = 100,
                ApiKey = "test-key"
            };

            var usages = new List<SLMS.Entity.EntityModel.ApiKeyUsages>
    {
        new SLMS.Entity.EntityModel.ApiKeyUsages { ApiKeyId = apiKeyId, IsActive = true, UsedUnit = 20, CreatedDate = DateTime.Now.AddMinutes(-30) },
        new SLMS.Entity.EntityModel.ApiKeyUsages { ApiKeyId = apiKeyId, IsActive = true, UsedUnit = 30, CreatedDate = DateTime.Now.AddMinutes(-10) }
    };

            // 🧱 Mock ApiKey (async-compatible)
            var apiKeyQueryable = new List<SLMS.Entity.EntityModel.ApiKeys> { apiKey }.AsQueryable();
            var mockApiKeyDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.ApiKeys>>();
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.ApiKeys>(apiKeyQueryable.Provider));
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.Expression).Returns(apiKeyQueryable.Expression);
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.ElementType).Returns(apiKeyQueryable.ElementType);
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.GetEnumerator()).Returns(() => apiKeyQueryable.GetEnumerator());
            mockApiKeyDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.ApiKeys>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.ApiKeys>(apiKeyQueryable.GetEnumerator()));

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(mockApiKeyDbSet.Object);

            // 🧱 Mock ApiKeyUsage (async-compatible)
            var usageQueryable = usages.AsQueryable();
            var mockUsageDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.ApiKeyUsages>>();
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.ApiKeyUsages>(usageQueryable.Provider));
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.Expression).Returns(usageQueryable.Expression);
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.ElementType).Returns(usageQueryable.ElementType);
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.GetEnumerator()).Returns(() => usageQueryable.GetEnumerator());
            mockUsageDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.ApiKeyUsages>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.ApiKeyUsages>(usageQueryable.GetEnumerator()));

            _unitOfWorkMock.Setup(u => u.ApiKeyUsage.GetQueryable())
                .Returns(mockUsageDbSet.Object);

            var command = new GetApiKeyUsagesStatisticCommand
            {
                ApiKeyId = apiKeyId,
                Filter = "1h"
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Thành công", result.Message);
            Assert.IsNotNull(result.Data);
        }


        [Test]
        public async Task Handle_ShouldReturn404_WhenApiKeyNotFound()
        {
            // Arrange
            var command = new GetApiKeyUsagesStatisticCommand
            {
                ApiKeyId = Guid.NewGuid()
            };

            // Mock empty API Keys
            var emptyApiKeys = new List<SLMS.Entity.EntityModel.ApiKeys>().AsQueryable();
            var mockApiKeyDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.ApiKeys>>();
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.ApiKeys>(emptyApiKeys.Provider));
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.Expression).Returns(emptyApiKeys.Expression);
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.ElementType).Returns(emptyApiKeys.ElementType);
            mockApiKeyDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeys>>().Setup(m => m.GetEnumerator()).Returns(() => emptyApiKeys.GetEnumerator());
            mockApiKeyDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.ApiKeys>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new Helper.Constant.TestAsyncEnumerator<SLMS.Entity.EntityModel.ApiKeys>(emptyApiKeys.GetEnumerator()));

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Returns(mockApiKeyDbSet.Object);

            // 🧩 Quan trọng: Mock ApiKeyUsage trả về query rỗng để tránh NullReference
            var emptyUsages = new List<SLMS.Entity.EntityModel.ApiKeyUsages>().AsQueryable();
            var mockUsageDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.ApiKeyUsages>>();
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.ApiKeyUsages>(emptyUsages.Provider));
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.Expression).Returns(emptyUsages.Expression);
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.ElementType).Returns(emptyUsages.ElementType);
            mockUsageDbSet.As<IQueryable<SLMS.Entity.EntityModel.ApiKeyUsages>>().Setup(m => m.GetEnumerator()).Returns(() => emptyUsages.GetEnumerator());
            mockUsageDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.ApiKeyUsages>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new Helper.Constant.TestAsyncEnumerator<SLMS.Entity.EntityModel.ApiKeyUsages>(emptyUsages.GetEnumerator()));

            _unitOfWorkMock.Setup(u => u.ApiKeyUsage.GetQueryable())
                .Returns(mockUsageDbSet.Object);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("API Key không tồn tại.", result.Message);
        }



        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            var command = new GetApiKeyUsagesStatisticCommand
            {
                ApiKeyId = Guid.NewGuid()
            };

            _unitOfWorkMock.Setup(u => u.ApiKey.GetQueryable())
                .Throws(new Exception("Simulated exception"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi xảy ra khi thống kê API.", result.Message);
            Assert.That(result.Data?.ToString(), Does.Contain("Simulated"));
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenFromDateGreaterThanToDate()
        {
            // Arrange
            var command = new GetApiKeyUsagesStatisticCommand
            {
                ApiKeyId = Guid.NewGuid(),
                FromDate = DateTime.Now,
                ToDate = DateTime.Now.AddDays(-1)
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Ngày bắt đầu không được lớn hơn ngày kết thúc.", result.Message);
        }

        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor()
        {
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }
    }
}
