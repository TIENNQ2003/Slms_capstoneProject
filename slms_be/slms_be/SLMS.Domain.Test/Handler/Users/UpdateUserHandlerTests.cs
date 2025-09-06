using System;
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
using System.Linq.Expressions;

namespace SLMS.Domain.Test.Handler.Users
{
    [TestFixture]
    public class UpdateUserHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
        private UpdateUserHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();

            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);

            _handler = new UpdateUserHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task Handle_WithValidRequest_ShouldUpdateUserSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "updated@example.com",
                Phone = "9876543210",
                FullName = "Updated User",
                Address = "Updated Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1234567890",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Cập nhật thành công");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Email == request.Email &&
                u.Phone == request.Phone &&
                u.FullName == request.FullName &&
                u.Address == request.Address)), Times.Once);

            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_WithPartialUpdate_ShouldUpdateOnlySpecifiedFields()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "partial@example.com",
                Phone = "5555555555",
                FullName = "Partial Update",
                Address = "Partial Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "original@example.com",
                Phone = "1111111111",
                FullName = "Original User",
                Address = "Original Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Cập nhật thành công");

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Email == "partial@example.com" &&
                u.Phone == "5555555555" &&
                u.FullName == "Partial Update" &&
                u.Address == "Partial Address")), Times.Once);
        }

        #endregion

        #region Validation Scenarios

        [Test]
        public async Task Handle_WithNonExistentUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "nonexistent@example.com",
                Phone = "1234567890",
                FullName = "Non Existent User",
                Address = "Test Address"
            };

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
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithInactiveUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "inactive@example.com",
                Phone = "1234567890",
                FullName = "Inactive User",
                Address = "Test Address"
            };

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
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "update@example.com",
                Phone = "1234567890",
                FullName = "Update User",
                Address = "Update Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Cập nhật thất bại");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_WhenDatabaseCommitReturnsNegative_ShouldReturnError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "update@example.com",
                Phone = "1234567890",
                FullName = "Update User",
                Address = "Update Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(-1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Cập nhật thất bại");
            result.Data.Should().Be(request);
        }

        #endregion

        #region Exception Handling

        [Test]
        public async Task Handle_WhenExceptionOccurs_ShouldReturnInternalServerError()
        {
            // Arrange
            var request = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "exception@example.com",
                Phone = "1234567890",
                FullName = "Exception User",
                Address = "Test Address"
            };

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
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "exception@example.com",
                Phone = "1234567890",
                FullName = "Exception User",
                Address = "Test Address"
            };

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
        public async Task Handle_WithEmptyStringValues_ShouldUpdateCorrectly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "",
                Phone = "",
                FullName = "",
                Address = ""
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Cập nhật thành công");

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Email == "" &&
                u.Phone == "" &&
                u.FullName == "" &&
                u.Address == "")), Times.Once);
        }

        [Test]
        public async Task Handle_WithNullAddress_ShouldUpdateCorrectly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = null
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Cập nhật thành công");

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Address == null)), Times.Once);
        }

        #endregion

        #region Cancellation Token

        [Test]
        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
        {
            // Arrange
            var request = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = request.Id,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(request.Id, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            using var cts = new CancellationTokenSource();
            cts.Cancel(); // Cancel immediately

            // Act
            var result = await _handler.Handle(request, cts.Token);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Cập nhật thành công");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region User Property Preservation

        [Test]
        public async Task Handle_ShouldPreserveUnchangedProperties()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new UpdateUserCommand
            {
                Id = userId,
                Email = "updated@example.com",
                Phone = "9876543210",
                FullName = "Updated User",
                Address = "Updated Address"
            };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "old@example.com",
                Phone = "1111111111",
                FullName = "Old User",
                Address = "Old Address",
                IsActive = true,
                Password = "oldpassword",
                CreatedDate = DateTime.Now.AddDays(-30),
                IsAdmin = false
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
                u.Id == userId &&
                u.Password == "oldpassword" &&
                u.CreatedDate == existingUser.CreatedDate &&
                u.IsAdmin == false &&
                u.IsActive == true)), Times.Once);
        }

        #endregion
    }
} 