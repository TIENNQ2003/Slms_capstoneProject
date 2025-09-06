using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Handler.Users;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Test.Handler.Users
{
    [TestFixture]
    public class DeleteUserHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
        private Mock<IRepository<SLMS.Entity.EntityModel.Topics>> _mockTopicRepository;
        private DeleteUserHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();
            _mockTopicRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Topics>>();

            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);
            _mockUnitOfWork.Setup(u => u.Topic).Returns(_mockTopicRepository.Object);

            _handler = new DeleteUserHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task Handle_WithValidUserId_ShouldDeleteUserSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var userTopics = new List<SLMS.Entity.EntityModel.Topics>
            {
                new SLMS.Entity.EntityModel.Topics { Id = Guid.NewGuid(), UserId = userId, IsActive = true },
                new SLMS.Entity.EntityModel.Topics { Id = Guid.NewGuid(), UserId = userId, IsActive = true }
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Xóa thành công");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Id == userId && u.IsActive == false)), Times.Once);

            _mockTopicRepository.Verify(r => r.Update(It.Is<List<SLMS.Entity.EntityModel.Topics>>(topics => 
                topics.All(t => t.IsActive == false))), Times.Once);

            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_WithUserHavingNoTopics_ShouldDeleteUserOnly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var emptyTopicsList = new List<SLMS.Entity.EntityModel.Topics>();

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(emptyTopicsList.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Xóa thành công");

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Id == userId && u.IsActive == false)), Times.Once);

            _mockTopicRepository.Verify(r => r.Update(It.IsAny<List<SLMS.Entity.EntityModel.Topics>>()), Times.Once);
        }

        #endregion

        #region Validation Scenarios

        [Test]
        public async Task Handle_WithNonExistentUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new DeleteUserCommand { Id = Guid.NewGuid() };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("404");
            result.Message.Should().Be("Người dùng không tồn tại");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Never);
            _mockTopicRepository.Verify(r => r.Update(It.IsAny<List<SLMS.Entity.EntityModel.Topics>>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithInactiveUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new DeleteUserCommand { Id = Guid.NewGuid() };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(false); // Inactive users return false

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("404");
            result.Message.Should().Be("Người dùng không tồn tại");
            result.Data.Should().Be(request);
        }

        #endregion

        #region Database Operation Scenarios

        [Test]
        public async Task Handle_WhenDatabaseCommitFails_ShouldReturnError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var userTopics = new List<SLMS.Entity.EntityModel.Topics>
            {
                new SLMS.Entity.EntityModel.Topics { Id = Guid.NewGuid(), UserId = userId, IsActive = true }
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Xóa thất bại");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
            _mockTopicRepository.Verify(r => r.Update(It.IsAny<List<SLMS.Entity.EntityModel.Topics>>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_WhenDatabaseCommitReturnsNegative_ShouldReturnError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var userTopics = new List<SLMS.Entity.EntityModel.Topics>
            {
                new SLMS.Entity.EntityModel.Topics { Id = Guid.NewGuid(), UserId = userId, IsActive = true }
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(-1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Xóa thất bại");
            result.Data.Should().Be(request);
        }

        #endregion

        #region Exception Handling

        [Test]
        public async Task Handle_WhenExceptionOccurs_ShouldReturnInternalServerError()
        {
            // Arrange
            var request = new DeleteUserCommand { Id = Guid.NewGuid() };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("500");
            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
            result.Message.Should().Contain("Database connection failed");
            result.Data.Should().Be(request);
        }

        [Test]
        public async Task Handle_WhenGetByIdThrowsException_ShouldReturnInternalServerError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ThrowsAsync(new Exception("User retrieval failed"));

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("500");
            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
            result.Message.Should().Contain("User retrieval failed");
            result.Data.Should().Be(request);
        }

        #endregion

        #region Edge Cases

        [Test]
        public async Task Handle_WithNullUser_ShouldHandleGracefully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync((SLMS.Entity.EntityModel.Users)null);

            var userTopics = new List<SLMS.Entity.EntityModel.Topics>();

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Xóa thành công");
        }

        [Test]
        public async Task Handle_WithUserHavingManyTopics_ShouldDeactivateAllTopics()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var userTopics = Enumerable.Range(0, 100)
                .Select(i => new SLMS.Entity.EntityModel.Topics 
                { 
                    Id = Guid.NewGuid(), 
                    UserId = userId, 
                    IsActive = true,
                    Name = $"Topic {i}"
                })
                .ToList();

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Xóa thành công");

            _mockTopicRepository.Verify(r => r.Update(It.Is<List<SLMS.Entity.EntityModel.Topics>>(topics => 
                topics.Count == 100 && topics.All(t => t.IsActive == false))), Times.Once);
        }

        #endregion

        #region Cancellation Token

        [Test]
        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new DeleteUserCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true
            };

            var userTopics = new List<SLMS.Entity.EntityModel.Topics>();

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(userTopics.AsQueryable());

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            using var cts = new CancellationTokenSource();
            cts.Cancel(); // Cancel immediately

            // Act
            var result = await _handler.Handle(request, cts.Token);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Xóa thành công");
            result.Data.Should().Be(request);
        }

        #endregion
    }
}
