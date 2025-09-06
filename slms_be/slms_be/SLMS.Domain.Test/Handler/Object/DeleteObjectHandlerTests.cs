using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using System.Linq.Expressions;

namespace SLMS.Domain.Tests.Handler.Object
{
    [TestFixture]
    public class DeleteObjectHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private IOptions<TiktokApiSettings> _tiktokApiSettings;
        private HttpClient _httpClient;
        private DeleteObjectHandler _handler;
        private Guid _testObjectId;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _tiktokApiSettings = Options.Create(new TiktokApiSettings());
            _httpClient = new HttpClient();
            _handler = new DeleteObjectHandler(
                _unitOfWorkMock.Object,
                _httpContextAccessorMock.Object,
                _tiktokApiSettings,
                _httpClient
            );
            _testObjectId = Guid.NewGuid();
        }

        private void SetupMockForObjectExists(SLMS.Entity.EntityModel.Objects obj)
        {
            _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId,null))
                .ReturnsAsync(obj);

            _unitOfWorkMock.Setup(u => u.TopicObject.GetQueryable(It.IsAny<Expression<Func<TopicObjects, bool>>>()))
      .Returns((Expression<Func<TopicObjects, bool>> predicate) =>
          new List<TopicObjects>
          {
            new TopicObjects { ObjectId = _testObjectId, IsActive = true }
          }.AsQueryable().Where(predicate) // áp dụng filter
      );
        }

        private void SetupMockForObjectExists(Guid objectId, SLMS.Entity.EntityModel.Objects obj)
        {
            // Mock GetById cho object
            _unitOfWorkMock.Setup(u => u.Object.GetById(objectId, null))
                .ReturnsAsync(obj);

            // Mock TopicObject.GetQueryable
            _unitOfWorkMock.Setup(u => u.TopicObject.GetQueryable(It.IsAny<Expression<Func<TopicObjects, bool>>>()))
                .Returns((Expression<Func<TopicObjects, bool>> predicate) =>
                    new List<TopicObjects>
                    {
                new TopicObjects { ObjectId = objectId, IsActive = true }
                    }.AsQueryable().Where(predicate)
                );

            // Mock CommitAsync để giả lập thành công
            _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);
        }

        [Test]
public async Task Handle_ShouldReturnSuccessResponse_WhenObjectIsSoftDeletedSuccessfully()
{
    // Arrange
    var objectId = Guid.NewGuid();
    var command = new DeleteObjectCommand { Id = objectId };

    // Setup mock object
    var mockObject = new SLMS.Entity.EntityModel.Objects
    {
        Id = objectId,
        IsActive = true
    };

    // Setup mock topic objects
    var mockTopicObjects = new List<TopicObjects>
    {
        new TopicObjects { ObjectId = objectId, IsActive = true }
    };

    // Setup mocks
    _unitOfWorkMock.Setup(u => u.Object.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(), null))
        .ReturnsAsync(true); // This is the key missing mock

    _unitOfWorkMock.Setup(u => u.Object.GetById(objectId, null))
        .ReturnsAsync(mockObject);

    _unitOfWorkMock.Setup(u => u.TopicObject.GetQueryable(It.IsAny<Expression<Func<TopicObjects, bool>>>()))
        .Returns<Expression<Func<TopicObjects, bool>>>(predicate => 
            mockTopicObjects.AsQueryable().Where(predicate));

    _unitOfWorkMock.Setup(u => u.TopicObject.Update(It.IsAny<IEnumerable<TopicObjects>>()))
        .Callback<IEnumerable<TopicObjects>>(updatedObjects => 
        {
            // Verify all topic objects are marked as inactive
            Assert.IsTrue(updatedObjects.All(o => !o.IsActive));
        });

    _unitOfWorkMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
        .ReturnsAsync(1); // Simulate successful save

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    Assert.Multiple(() =>
    {
        // Verify response
        Assert.AreEqual("200", result.StatusCode);
        Assert.AreEqual("Xóa thành công", result.Message);
        Assert.AreEqual(command, result.Data);

        // Verify object was marked as inactive
        Assert.IsFalse(mockObject.IsActive);
    });

    // Verify interactions
    _unitOfWorkMock.Verify(u => u.Object.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Objects, bool>>>(),null));
    _unitOfWorkMock.Verify(u => u.Object.GetById(objectId, null), Times.Once);
    _unitOfWorkMock.Verify(u => u.TopicObject.Update(It.IsAny<IEnumerable<TopicObjects>>()), Times.Once);
    _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
}
        [Test]
        public async Task Handle_ShouldReturn404_WhenObjectNotFound()
        {
            // Arrange
            var command = new DeleteObjectCommand { Id = _testObjectId };

            _unitOfWorkMock.Setup(u => u.Object.GetById(_testObjectId,null))
                .ReturnsAsync((SLMS.Entity.EntityModel.Objects)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Đối tượng không tồn tại", result.Message);
        }
    }
}
