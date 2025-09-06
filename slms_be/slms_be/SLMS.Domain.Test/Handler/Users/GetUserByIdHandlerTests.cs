using System;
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
using SLMS.Domain.ViewModel.Users;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Test.Handler.Users
{
    [TestFixture]
    public class GetUserByIdHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
        private GetUserByIdHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();

            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);

            _handler = new GetUserByIdHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task Handle_WithValidUserId_ShouldReturnUserSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new GetUserByUserIdCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true,
                MaxCrawlTime = 100,
                CreatedDate = DateTime.Now.AddDays(-30)
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Lấy dữ liệu thành công");
            result.Data.Should().NotBeNull();

            var userData = result.Data as UserViewModel;
            userData.Should().NotBeNull();
            userData.Id.Should().Be(userId);
            userData.Email.Should().Be("test@example.com");
            userData.Phone.Should().Be("1234567890");
            userData.FullName.Should().Be("Test User");
            userData.Address.Should().Be("Test Address");
            userData.IsActive.Should().Be(true);
            userData.MaxCrawlTime.Should().Be(100);
        }

        [Test]
        public async Task Handle_WithUserHavingNullValues_ShouldReturnUserWithNullValues()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new GetUserByUserIdCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = null,
                FullName = "Test User",
                Address = null,
                IsActive = true,
                MaxCrawlTime = null,
                CreatedDate = DateTime.Now.AddDays(-30)
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Lấy dữ liệu thành công");

            var userData = result.Data as UserViewModel;
            userData.Should().NotBeNull();
            userData.Phone.Should().BeNull();
            userData.Address.Should().BeNull();
            userData.MaxCrawlTime.Should().BeNull();
        }

        #endregion

        #region Validation Scenarios

        [Test]
        public async Task Handle_WithNonExistentUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new GetUserByUserIdCommand { Id = Guid.NewGuid() };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("404");
            result.Message.Should().Be("Đối tượng không tồn tại");
            result.Data.Should().Be(request);

            _mockUserRepository.Verify(r => r.GetById(It.IsAny<Guid>(), null), Times.Never);
        }

        [Test]
        public async Task Handle_WithInactiveUser_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new GetUserByUserIdCommand { Id = Guid.NewGuid() };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(false); // Inactive users return false

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("404");
            result.Message.Should().Be("Đối tượng không tồn tại");
            result.Data.Should().Be(request);
        }

        #endregion

        #region Exception Handling

        [Test]
        public async Task Handle_WhenExceptionOccurs_ShouldReturnInternalServerError()
        {
            // Arrange
            var request = new GetUserByUserIdCommand { Id = Guid.NewGuid() };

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
            var request = new GetUserByUserIdCommand { Id = userId };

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
        public async Task Handle_WithEmptyGuid_ShouldReturnNotFoundError()
        {
            // Arrange
            var request = new GetUserByUserIdCommand { Id = Guid.Empty };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("404");
            result.Message.Should().Be("Đối tượng không tồn tại");
            result.Data.Should().Be(request);
        }

        [Test]
        public async Task Handle_WithUserHavingSpecialCharacters_ShouldReturnUserCorrectly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new GetUserByUserIdCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test+special@example.com",
                Phone = "+1-234-567-8900",
                FullName = "Test User with Special Characters: @#$%^&*()",
                Address = "123 Main St., Apt #4B, City, State 12345",
                IsActive = true,
                MaxCrawlTime = 50,
                CreatedDate = DateTime.Now.AddDays(-15)
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Lấy dữ liệu thành công");

            var userData = result.Data as UserViewModel;
            userData.Should().NotBeNull();
            userData.Email.Should().Be("test+special@example.com");
            userData.Phone.Should().Be("+1-234-567-8900");
            userData.FullName.Should().Be("Test User with Special Characters: @#$%^&*()");
            userData.Address.Should().Be("123 Main St., Apt #4B, City, State 12345");
        }

        #endregion

        #region Cancellation Token

        [Test]
        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new GetUserByUserIdCommand { Id = userId };

            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address",
                IsActive = true,
                MaxCrawlTime = 100,
                CreatedDate = DateTime.Now.AddDays(-30)
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            using var cts = new CancellationTokenSource();
            cts.Cancel(); // Cancel immediately

            // Act
            var result = await _handler.Handle(request, cts.Token);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Lấy dữ liệu thành công");
            result.Data.Should().NotBeNull();
        }

        #endregion

        #region Data Mapping

        [Test]
        public async Task Handle_ShouldMapAllUserPropertiesCorrectly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new GetUserByUserIdCommand { Id = userId };

            var createdDate = DateTime.Now.AddDays(-45);
            var existingUser = new SLMS.Entity.EntityModel.Users
            {
                Id = userId,
                Email = "mapping@example.com",
                Phone = "9876543210",
                FullName = "Mapping Test User",
                Address = "Mapping Test Address",
                IsActive = true,
                MaxCrawlTime = 200,
                CreatedDate = createdDate,
                IsAdmin = true
            };

            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
                .ReturnsAsync(true);

            _mockUserRepository.Setup(r => r.GetById(userId, null))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            var userData = result.Data as UserViewModel;
            userData.Should().NotBeNull();
            userData.Id.Should().Be(userId);
            userData.Email.Should().Be("mapping@example.com");
            userData.Phone.Should().Be("9876543210");
            userData.FullName.Should().Be("Mapping Test User");
            userData.Address.Should().Be("Mapping Test Address");
            userData.IsActive.Should().Be(true);
            userData.MaxCrawlTime.Should().Be(200);
            userData.CreatedDate.Should().BeCloseTo(createdDate, TimeSpan.FromSeconds(1));
        }

        #endregion
    }
}
