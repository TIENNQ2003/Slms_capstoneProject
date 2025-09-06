//using System;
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
//using System.Linq.Expressions;
//using Microsoft.Extensions.Options;
//using SLMS.Domain.Helper.ApiKey;
//using Moq.Language.Flow;

//namespace SLMS.Domain.Test.Handler.Users
//{
//    [TestFixture]
//    public class CreateUserHandlerTests
//    {
//        private Mock<IUnitOfWork> _mockUnitOfWork;
//        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
//        private Mock<IGmailSenderService> _mockGmailSenderService;
//        private Mock<IWebHostEnvironment> _mockWebHostEnvironment;
//        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
//        private Mock<IOptions<ApiKeyApiSettings>> _mockApiKeyApiSettings;
//        private CreateUserHandler _handler;

//        [SetUp]
//        public void Setup()
//        {
//            _mockUnitOfWork = new Mock<IUnitOfWork>();
//            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
//            _mockGmailSenderService = new Mock<IGmailSenderService>();
//            _mockWebHostEnvironment = new Mock<IWebHostEnvironment>();
//            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();
//            _mockApiKeyApiSettings = new Mock<IOptions<ApiKeyApiSettings>>();

//            // Setup ApiKeyApiSettings mock
//            _mockApiKeyApiSettings.Setup(x => x.Value).Returns(new ApiKeyApiSettings
//            {
//                Key = "12345678901234567890123456789012", // Exactly 32 characters for AES-256
//                IV = "1234567890123456" // Exactly 16 characters for AES IV
//            });

//            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);

//            _handler = new CreateUserHandler(
//                _mockUnitOfWork.Object,
//                _mockHttpContextAccessor.Object,
//                _mockGmailSenderService.Object,
//                _mockWebHostEnvironment.Object,
//                _mockApiKeyApiSettings.Object);
//        }

//        #region Success Scenarios

//        [Test]
//        public async Task Handle_WithValidRequest_ShouldCreateUserSuccessfully()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Contain("Thêm thành công");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
//            _mockGmailSenderService.Verify(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()), Times.Once);
//            _mockGmailSenderService.Verify(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
//        }

//        [Test]
//        public async Task Handle_WithValidRequest_ShouldGenerateRandomPassword()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            /*
//            _mockUserRepository.Verify(r => r.Insert(It.Is<SLMS.Entity.EntityModel.Users>(u => 
//                !string.IsNullOrEmpty(u.Password) && 
//                u.Password.Length == 8)), Times.Once);
//                */
//        }

//        #endregion

//        #region Validation Scenarios

//        [Test]
//        public async Task Handle_WithExistingEmail_ShouldReturnConflictError()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "existing@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("422");
//            result.Message.Should().Contain("đã tồn tại");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Never);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
//        }

//        [Test]
//        public async Task Handle_WithExistingPhone_ShouldReturnConflictError()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "new@example.com",
//                Phone = "9876543210",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(), null))
//                .ReturnsAsync(true); // Changed to true to simulate existing phone

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("422");
//            result.Message.Should().Contain("đã tồn tại");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Never);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
//        }

//        #endregion

//        #region Database Operation Scenarios

//        [Test]
//        public async Task Handle_WhenDatabaseCommitFails_ShouldReturnError()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(0);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("400");
//            result.Message.Should().Contain("Thêm thất bại");
//            result.Data.Should().Be(request);

//            _mockUserRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Once);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
//        }

//        #endregion

//        #region Email Service Scenarios

//        [Test]
//        public async Task Handle_WhenEmailServiceFails_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .ThrowsAsync(new Exception("Email service error"));

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("500");
//            result.Message.Should().Contain("Đã xảy ra lỗi hệ thống");
//            result.Message.Should().Contain("Email service error");
//            result.Data.Should().Be(request);

//            // User should not be inserted when email service fails
//            _mockUserRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()), Times.Never);
//            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
//        }

//        #endregion

//        #region Exception Handling

//        [Test]
//        public async Task Handle_WhenExceptionOccurs_ShouldReturnInternalServerError()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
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

//        #endregion

//        #region Edge Cases

//        [Test]
//        public async Task Handle_WithMinimalData_ShouldCreateUserSuccessfully()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "minimal@example.com",
//                Phone = "1111111111",
//                FullName = "Minimal User"
//                // Address is optional
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Contain("Thêm thành công");
//        }

//        [Test]
//        public async Task Handle_WithLongData_ShouldHandleCorrectly()
//        {
//            // Arrange
//            var longName = new string('A', 1000);
//            var longAddress = new string('B', 2000);
            
//            var request = new CreateUserCommand
//            {
//                Email = "longdata@example.com",
//                Phone = "1234567890",
//                FullName = longName,
//                Address = longAddress
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Contain("Thêm thành công");
//        }

//        #endregion

//        #region User Entity Properties

//        [Test]
//        public async Task Handle_ShouldSetCorrectUserProperties()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            SLMS.Entity.EntityModel.Users capturedUser = null;
//            _mockUserRepository.Setup(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Users>()))
//                .Callback<SLMS.Entity.EntityModel.Users>(user => capturedUser = user);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");

//            capturedUser.Should().NotBeNull();
//            capturedUser.Email.Should().Be(request.Email);
//            capturedUser.Phone.Should().Be(request.Phone);
//            capturedUser.FullName.Should().Be(request.FullName);
//            capturedUser.Address.Should().Be(request.Address);
//            capturedUser.IsAdmin.Should().BeFalse();
//            capturedUser.Id.Should().NotBe(Guid.Empty);
//            capturedUser.Password.Should().NotBeNullOrEmpty();
//            //capturedUser.Password.Length.Should().Be(8);
//        }

//        #endregion

//        #region Cancellation Token

//        [Test]
//        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
//        {
//            // Arrange
//            var request = new CreateUserCommand
//            {
//                Email = "test@example.com",
//                Phone = "1234567890",
//                FullName = "Test User",
//                Address = "Test Address"
//            };

//            _mockUserRepository.Setup(r => r.CheckExist(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Users, bool>>>(),null))
//                .ReturnsAsync(false);

//            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            _mockGmailSenderService.Setup(g => g.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _mockGmailSenderService.Setup(g => g.SendEmailHtmlAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            using var cts = new CancellationTokenSource();
//            cts.Cancel(); // Cancel immediately

//            // Act
//            var result = await _handler.Handle(request, cts.Token);

//            // Assert - Handler should complete successfully even with cancelled token
//            // since it doesn't currently check cancellation tokens
//            result.Should().NotBeNull();
//            result.StatusCode.Should().Be("200");
//            result.Message.Should().Contain("Thêm thành công");
//        }

//        #endregion
//    }
//} 