using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Auth.ForgotPassword; // Chứa ChangePasswordCommand
using SLMS.Domain.Handler.Auth;
using SLMS.Domain.Service.Interface.User;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.UnitTests.Handlers.Auth
{
    [TestFixture]
    public class ChangePasswordHandlerTests
    {
        private ChangePasswordHandler _handler;
        private SLMSDBContext _dbContext;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IConfiguration> _mockConfiguration;
        private Mock<ICurrentUserService> _mockCurrentUserService;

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
            _mockCurrentUserService = new Mock<ICurrentUserService>();

            _handler = new ChangePasswordHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object,
                _mockConfiguration.Object,
                _dbContext,
                _mockCurrentUserService.Object
            );
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenPasswordEmpty()
        {
            var command = new ChangePasswordCommand
            {
                CurrentPassword = "",
                NewPassword = ""
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Vui lòng nhập mật khẩu hiện tại và mật khẩu mới", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenNewPasswordSameAsCurrent()
        {
            var command = new ChangePasswordCommand
            {
                CurrentPassword = "123456",
                NewPassword = "123456"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Mật khẩu mới phải khác mật khẩu cũ", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn401_WhenUserIdIsNull()
        {
            _mockCurrentUserService.Setup(s => s.GetUserId()).Returns((string)null);

            var command = new ChangePasswordCommand
            {
                CurrentPassword = "123456",
                NewPassword = "newpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("401", result.StatusCode);
            Assert.AreEqual("Unauthorized", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenUserNotFound()
        {
            _mockCurrentUserService.Setup(s => s.GetUserId()).Returns(Guid.NewGuid().ToString());

            var command = new ChangePasswordCommand
            {
                CurrentPassword = "123456",
                NewPassword = "newpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Không tìm thấy người dùng", result.Message);
        }

        //[Test]
        //public async Task Handle_ShouldReturn401_WhenUserIdMismatch()
        //{
        //    var user = new Entity.EntityModel.Users
        //    {
        //        Id = Guid.NewGuid(),
        //        Address = "Nguyễn Tùng Dương",
        //        FullName = "Nguyễn Tùng Dương",
        //        Phone = "0964899003",
        //        Email = "test@example.com",
        //        Password = "123456"
        //    };
        //    _dbContext.Users.Add(user);

        //    await _dbContext.SaveChangesAsync();

        //    _mockCurrentUserService.Setup(s => s.GetUserId()).Returns(Guid.NewGuid().ToString());

        //    var command = new ChangePasswordCommand
        //    {
        //        CurrentPassword = "123456",
        //        NewPassword = "newpass"
        //    };

        //    var result = await _handler.Handle(command, CancellationToken.None);

        //    Assert.AreEqual("401", result.StatusCode);
        //    Assert.AreEqual("Unauthorized", result.Message);
        //}

        [Test]
        public async Task Handle_ShouldReturn400_WhenCurrentPasswordIncorrect()
        {
            var user = new Entity.EntityModel.Users
            {
                Id = Guid.NewGuid(),
                FullName = "Nguyễn Tùng Dương",
                Address = "Hòa Lạc",
                Phone = "0964899003",
                Email = "test@example.com",
                Password = "123456"
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            _mockCurrentUserService.Setup(s => s.GetUserId()).Returns(user.Id.ToString());

            var command = new ChangePasswordCommand
            {
                CurrentPassword = "wrongpass",
                NewPassword = "newpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Bạn đã nhập không đúng mật khẩu cũ", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenPasswordChangedSuccessfully()
        {
            var user = new Entity.EntityModel.Users
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                Address = "Hòa Lạc",
                Phone = "0964899003",
                FullName = "Nguyễn Tùng Dương",
                Password = "123456"
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            _mockCurrentUserService.Setup(s => s.GetUserId()).Returns(user.Id.ToString());

            var command = new ChangePasswordCommand
            {
                CurrentPassword = "123456",
                NewPassword = "newpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Đổi mật khẩu thành công!", result.Message);

            var updatedUser = await _dbContext.Users.FirstAsync();
            Assert.AreEqual("newpass", updatedUser.Password);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenUnexpectedError()
        {
            // ép _mockCurrentUserService gây exception
            _mockCurrentUserService.Setup(s => s.GetUserId()).Throws(new Exception("Unexpected"));

            var command = new ChangePasswordCommand
            {
                CurrentPassword = "123456",
                NewPassword = "newpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
            Assert.IsTrue(result.Message.Contains("Đã xảy ra lỗi hệ thống"));
        }
    }
}