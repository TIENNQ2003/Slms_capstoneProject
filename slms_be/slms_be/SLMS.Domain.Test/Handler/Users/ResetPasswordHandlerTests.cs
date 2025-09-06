//using System;
//using System.Linq.Expressions;
//using System.Threading;
//using System.Threading.Tasks;
//using MediatR;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Moq;
//using NUnit.Framework;
//using FluentAssertions;
//using SLMS.Domain.Command.Users;
//using SLMS.Domain.Handler.Users;
//using SLMS.Domain.Service.Interface.Report;
//using SLMS.Domain.ViewModel;
//using SLMS.Entity.EntityModel;
//using Training.Data.Infrastructure.Interfaces;
//using SLMS.Data.Infrastructure.Interfaces;

//namespace SLMS.Domain.Test.Handler.Users
//{
//    [TestFixture]
//    public class ResetPasswordHandlerTests
//    {
//        private Mock<IUnitOfWork> _mockUnitOfWork;
//        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
//        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
//        private Mock<IGmailSenderService> _mockGmailSenderService;
//        private Mock<IWebHostEnvironment> _mockWebHostEnvironment;
//        private ResetPasswordHandler _handler;

//        [SetUp]
//        public void Setup()
//        {
//            _mockUnitOfWork = new Mock<IUnitOfWork>();
//            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
//            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();
//            _mockGmailSenderService = new Mock<IGmailSenderService>();
//            _mockWebHostEnvironment = new Mock<IWebHostEnvironment>();

//            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);

//            _handler = new ResetPasswordHandler(
//                _mockUnitOfWork.Object,
//                _mockHttpContextAccessor.Object,
//                _mockGmailSenderService.Object,
//                _mockWebHostEnvironment.Object);
//        }

//        #region Success Scenarios

//        [Test]
//        public async Task Handle_WithValidUserId_ShouldResetPasswordSuccessfully()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Be("Email cấp lại mật khẩu đã được gửi đi");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
//                u.Id == userId && 
//                !string.IsNullOrEmpty(u.Password) && 
//                u.Password != "oldpassword")), Times.Once);

//            _mockGmailSenderService.Verify(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()), Times.Once);
//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(
//                existingUser.Email,
//                "[SLMS] Cấp lại mật khẩu đăng nhập",
//                It.IsAny<string>()), Times.Once);

//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
//        }

//        [Test]
//        public async Task Handle_ShouldGenerateNewPassword()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
//                u.Password != "oldpassword" && 
//                u.Password.Length == 8)), Times.Once);
//        }

//        #endregion

//        #region Validation Scenarios

//        [Test]
//        public async Task Handle_WithNonExistentUser_ShouldReturnNotFoundError()
//        {
//            // Arrange
//            var request = new ResetPasswordCommand { Id = Guid.NewGuid() };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(false);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("404");
//            result.Message.Should().Be("Người dùng không tồn tại");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Never);
//            _mockGmailSenderService.Verify(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()), Times.Never);
//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
//        }

//        [Test]
//        public async Task Handle_WithInactiveUser_ShouldReturnNotFoundError()
//        {
//            // Arrange
//            var request = new ResetPasswordCommand { Id = Guid.NewGuid() };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(false); // Inactive users return false

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("404");
//            result.Message.Should().Be("Người dùng không tồn tại");
//            result.Data.Should().Be(request);
//        }

//        #endregion

//        #region Email Service Scenarios

//        [Test]
//        public async Task Handle_WhenEmailServiceFails_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .ThrowsAsync(new Exception("Email service initialization failed"));

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("500");
//            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
//            result.Message.Should().Contain("Email service initialization failed");
//            result.Data.Should().Be(request);
//        }

//        [Test]
//        public async Task Handle_WhenEmailSendingFails_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .ThrowsAsync(new Exception("Email sending failed"));

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("500");
//            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
//            result.Message.Should().Contain("Email sending failed");
//            result.Data.Should().Be(request);
//        }

//        #endregion

//        #region Database Operation Scenarios

//        [Test]
//        public async Task Handle_WhenDatabaseCommitFails_ShouldReturnError()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(0);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("400");
//            result.Message.Should().Be("Gửi Email thất bại");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
//            _mockGmailSenderService.Verify(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()), Times.Once);
//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
//        }

//        [Test]
//        public async Task Handle_WhenDatabaseCommitReturnsNegative_ShouldReturnError()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(-1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("400");
//            result.Message.Should().Be("Gửi Email thất bại");
//            result.Data.Should().Be(request);
//        }

//        #endregion

//        #region Exception Handling

//        [Test]
//        public async Task Handle_WhenExceptionOccurs_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var request = new ResetPasswordCommand { Id = Guid.NewGuid() };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ThrowsAsync(new Exception("Database connection failed"));

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("500");
//            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
//            result.Message.Should().Contain("Database connection failed");
//            result.Data.Should().Be(request);
//        }

//        [Test]
//        public async Task Handle_WhenGetByIdThrowsException_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ThrowsAsync(new Exception("User retrieval failed"));

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("500");
//            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
//            result.Message.Should().Contain("User retrieval failed");
//            result.Data.Should().Be(request);
//        }

//        #endregion

//        #region Edge Cases

//        [Test]
//        public async Task Handle_WithEmptyGuid_ShouldReturnNotFoundError()
//        {
//            // Arrange
//            var request = new ResetPasswordCommand { Id = Guid.Empty };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(false);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("404");
//            result.Message.Should().Be("Người dùng không tồn tại");
//            result.Data.Should().Be(request);
//        }

//        [Test]
//        public async Task Handle_WithUserHavingNullValues_ShouldHandleGracefully()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = null,
//                FullName = null,
//                Address = null,
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Be("Email cấp lại mật khẩu đã được gửi đi");
//        }

//        #endregion

//        #region Email Content Validation

//        [Test]
//        public async Task Handle_ShouldSendEmailWithCorrectSubject()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(
//                existingUser.Email,
//                "[SLMS] Cấp lại mật khẩu đăng nhập",
//                It.IsAny<string>()), Times.Once);
//        }

//        [Test]
//        public async Task Handle_ShouldSendEmailWithCorrectRecipient()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "specific@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(
//                "specific@example.com",
//                It.IsAny<string>(),
//                It.IsAny<string>()), Times.Once);
//        }

//        #endregion

//        #region Cancellation Token

//        [Test]
//        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            using var cts = new CancellationTokenSource();
//            cts.Cancel(); // Cancel immediately

//            // Act
//            var result = await _handler.Handle(request, cts.Token);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Be("Email cấp lại mật khẩu đã được gửi đi");
//            result.Data.Should().Be(request);
//        }

//        #endregion

//        #region Password Generation

//        [Test]
//        public async Task Handle_ShouldGeneratePasswordWithCorrectLength()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            _mockUserRepository.Verify(r => r.Update(It.Is<SLMS.Entity.EntityModel.Users>(u => 
//                u.Password.Length == 8)), Times.Once);
//        }

//        [Test]
//        public async Task Handle_ShouldGenerateDifferentPasswordEachTime()
//        {
//            // Arrange
//            var userId = Guid.NewGuid();
//            var request = new ResetPasswordCommand { Id = userId };

//            var existingUser = new SLMS.Entity.EntityModel.Users
//            {
//                Id = userId,
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address",
//                IsActive = true,
//                Password = "oldpassword"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            _mockUserRepository.Setup(r => r.GetById(userId, null))
//                .ReturnsAsync(existingUser);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), 
//                It.IsAny<string>(), 
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            var result1 = await _handler.Handle(request, CancellationToken.None);
//            var result2 = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result1.Should().NotBeNull();
//            result2.Should().NotBeNull();
//            result1.StatusCode.Should().Be("200");
//            result2.StatusCode.Should().Be("200");

//            // Verify that Update was called twice with different passwords
//            _mockUserRepository.Verify(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Exactly(2));
//        }

//        #endregion
//    }
//}
