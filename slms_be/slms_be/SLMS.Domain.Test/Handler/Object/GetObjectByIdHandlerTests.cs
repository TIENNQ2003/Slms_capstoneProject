using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Entity.EntityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using System.Linq.Expressions;

namespace SLMS.Domain.Tests.Handler.Object
{
    [TestFixture]
    public class GetObjectByIdHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private IOptions<TiktokApiSettings> _tiktokApiSettings;
        private HttpClient _httpClient;
        private GetObjectByIdHandler _handler;
        private Guid _testObjectId;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _tiktokApiSettings = Options.Create(new TiktokApiSettings());
            _httpClient = new HttpClient();
            _handler = new GetObjectByIdHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _tiktokApiSettings,
                _httpClient
            );
            _testObjectId = Guid.NewGuid();
        }

        [Test]
        public async Task Handle_ShouldReturnObject_WhenObjectExists()
        {
            // Arrange
            var command = new GetObjectByIdCommand { Id = _testObjectId };

            var mockObject = new SLMS.Entity.EntityModel.Objects
            {
                Id = _testObjectId,
                Name = "Test Object",
                Url = "https://example.com",
                ObjectPlatform = Entity.EntityModel.Platform.Tiktok,
                Type = "Type1",
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            _unitOfWorkMock.Setup(u => u.Object.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(),null))
                .ReturnsAsync(true);

            _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId, null))
                .ReturnsAsync(mockObject);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.IsNull(result.Message); // Message should be null for success case
            Assert.IsInstanceOf<ObjectViewModel>(result.Data);

            var objectViewModel = result.Data as ObjectViewModel;
            Assert.AreEqual(mockObject.Id, objectViewModel.Id);
            Assert.AreEqual(mockObject.Name, objectViewModel.Name);
            Assert.AreEqual(mockObject.Url, objectViewModel.Url);
            Assert.AreEqual(mockObject.ObjectPlatform, objectViewModel.ObjectPlatform);
            Assert.AreEqual(mockObject.Type, objectViewModel.Type);
            Assert.AreEqual(mockObject.CreatedDate, objectViewModel.CreatedDate);
            Assert.AreEqual(mockObject.IsActive, objectViewModel.IsActive);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenObjectDoesNotExist()
        {
            // Arrange
            var command = new GetObjectByIdCommand { Id = _testObjectId };

            _unitOfWorkMock.Setup(u => u.Object.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(),null))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Đối tượng không tồn tại", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionOccurs()
        {
            // Arrange
            var command = new GetObjectByIdCommand { Id = _testObjectId };

            _unitOfWorkMock.Setup(u => u.Object.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(),null))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Đã xảy ra lỗi hệ thống: Test exception", result.Message);
            Assert.AreEqual(command, result.Data);
        }
    }
}