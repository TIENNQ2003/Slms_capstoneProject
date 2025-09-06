using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.Handler.Auth;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Auth
{
    [TestFixture]
    public class SignInHandlerTests
    {
        private SignInHandler _handler;
        private SLMSDBContext _dbContext;
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IHttpContextAccessor> _httpContextMock;
        private Mock<IConfiguration> _configMock;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SLMSDBContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new SLMSDBContext(options);

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _httpContextMock = new Mock<IHttpContextAccessor>();
            _configMock = new Mock<IConfiguration>();

            // Dummy JWT config
            _configMock.Setup(c => c["Jwt:Key"]).Returns("a30a731d-6000-422c-beed-af7ea596e430");
            _configMock.Setup(c => c["Jwt:Issuer"]).Returns("/auth/sign-in");
            _configMock.Setup(c => c["Jwt:Audience"]).Returns("social-listening");

            _handler = new SignInHandler(_unitOfWorkMock.Object, _httpContextMock.Object, _configMock.Object, _dbContext);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WhenCredentialsAreValid()
        {
            var user = new Users
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                Password = "123456",
                Address = "Hòa Lạc, Thạch Thất",
                FullName = "Peter",
                Phone = "0964899003",
                IsActive = true,
                DeletedDate = null,
                IsAdmin = true,
                Provider = AuthProvider.Local
            };
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            var command = new SignInCommand
            {
                Email = "test@example.com",
                Password = "123456"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual("Đăng nhập thành công", result.Message);
            Assert.IsNotNull(result.Data);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenPasswordIncorrect()
        {
            var user = new Users
            {
                Id = Guid.NewGuid(),
                Email = "wrongpass@example.com",
                Password = "correctpass",
                IsActive = true,
                Address = "Hòa Lạc, Thạch Thất",
                FullName = "Peter",
                Phone = "0964899003",
                DeletedDate = null,
                IsAdmin = false,
                Provider = AuthProvider.Local
            };
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            var command = new SignInCommand
            {
                Email = "wrongpass@example.com",
                Password = "wrongpass"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Sai mật khẩu!", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn404_WhenEmailNotFound()
        {
            var command = new SignInCommand
            {
                Email = "notfound@example.com",
                Password = "123"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Email không tồn tại. Vui lòng kiểm tra lại", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenGoogleAccount()
        {
            var user = new Users
            {
                Id = Guid.NewGuid(),
                Email = "googleuser@example.com",
                Password = "",
                IsActive = true,
                Address = "Hòa Lạc, Thạch Thất",
                FullName = "Peter",
                Phone = "0964899003",
                DeletedDate = null,
                IsAdmin = false,
                Provider = AuthProvider.Google
            };
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            var command = new SignInCommand
            {
                Email = "googleuser@example.com",
                Password = "anything"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Tài khoản này được đăng ký bằng Google. Vui lòng sử dụng đăng nhập Google!", result.Message);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenEmailOrPasswordIsMissing()
        {
            var command = new SignInCommand
            {
                Email = "",
                Password = ""
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
            Assert.AreEqual("Email và mật khẩu là bắt buộc", result.Message);
        }
    }
}

