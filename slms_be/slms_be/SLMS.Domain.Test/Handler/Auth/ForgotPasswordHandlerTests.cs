using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Auth.ForgotPassword;
using SLMS.Domain.Handler.Auth;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.UnitTests.Handlers.Auth
{
    [TestFixture]
    public class ForgotPasswordHandlerTests
    {
        private ForgotPasswordHandler _handler;
        private SLMSDBContext _dbContext;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IConfiguration> _mockConfiguration;
        private Mock<IGmailSenderService> _mockGmailSenderService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SLMSDBContext>()
                .UseInMemoryDatabase(databaseName: $"SLMSDB_{Guid.NewGuid()}")
                .Options;

            _dbContext = new SLMSDBContext(options);
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockGmailSenderService = new Mock<IGmailSenderService>();

            _handler = new ForgotPasswordHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object,
                _mockConfiguration.Object,
                _dbContext,
                _mockGmailSenderService.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenEmailIsEmpty()
        {
            var command = new ForgotPasswordCommand { Email = "" };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Hãy nhập email của bạn!", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenEmailNotExists()
        {
            var command = new ForgotPasswordCommand { Email = "notfound@example.com" };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Email không tồn tại", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenEmailExists_AndSendMailSuccess()
        {
            // Arrange
            var user = new Entity.EntityModel.Users
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                IsActive = true,
                Address = "",
                Phone = "0964899003",
                Password = "oldpass",
                FullName = "Test User"
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            _mockGmailSenderService
                .Setup(s => s.SendEmailAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var command = new ForgotPasswordCommand { Email = "test@example.com" };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Mật khẩu mới đã được gửi về email của bạn", result.Message);

            var updatedUser = await _dbContext.Users.FirstAsync();
            Assert.AreNotEqual("oldpass", updatedUser.Password); // Password đã thay đổi
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenSendMailFails()
        {
            // Arrange
            var user = new Entity.EntityModel.Users
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                IsActive = true,
                Address = "",
                Phone = "0964899003",
                Password = "oldpass",
                FullName = "Test User"
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            _mockGmailSenderService
                .Setup(s => s.SendEmailAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new Exception("SMTP error"));

            var command = new ForgotPasswordCommand { Email = "test@example.com" };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.IsTrue(result.Message.Contains("Không thể gửi email"));
        }
    }
}