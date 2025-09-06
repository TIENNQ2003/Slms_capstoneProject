
//using Moq;
//using SLMS.Domain.Command.Auth.SignUp;
//using SLMS.Domain.Handler.Auth;
//using SLMS.Domain.Service.Interface.Report;
//using SLMS.Domain.ViewModel;
//using SLMS.Entity.EntityModel;
//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Training.Data.Infrastructure.Interfaces;
//using System.Collections.Generic;
//using NUnit.Framework;
//using Assert = NUnit.Framework.Assert;


//namespace SLMS.Tests.Handler.Auth
//{
//    [TestFixture]
//    public class RequestOtpHandlerTests
//    {
//        private RequestOtpHandler _handler;
//        private Mock<IGmailSenderService> _gmailSenderServiceMock;
//        private Mock<IWebHostEnvironment> _envMock;
//        private Mock<IHttpContextAccessor> _httpContextMock;
//        private Mock<IUnitOfWork> _unitOfWorkMock;
//        private DbContextOptions<SLMS.Data.DBContext.SLMSDBContext> _dbOptions;
//        private SLMS.Data.DBContext.SLMSDBContext _dbContext;
//        private Mock<IConfiguration> _configurationMock;

//        [SetUp]
//        public void Setup()
//        {
//            _dbOptions = new DbContextOptionsBuilder<SLMS.Data.DBContext.SLMSDBContext>()
//                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
//                .Options;

//            _dbContext = new SLMS.Data.DBContext.SLMSDBContext(_dbOptions);
//            _gmailSenderServiceMock = new Mock<IGmailSenderService>();
//            _envMock = new Mock<IWebHostEnvironment>();
//            _httpContextMock = new Mock<IHttpContextAccessor>();
//            _unitOfWorkMock = new Mock<IUnitOfWork>();
//            _configurationMock = new Mock<IConfiguration>();

//            _handler = new RequestOtpHandler(
//                _unitOfWorkMock.Object,
//                _gmailSenderServiceMock.Object,
//                _envMock.Object,
//                _httpContextMock.Object,
//                _dbContext,
//                _configurationMock.Object
//            );
//        }

//        [Test]
//        public async Task Handle_ShouldReturn400_WhenEmailIsEmpty()
//        {
//            var command = new RequestOtpCommand { Email = "" };

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("400", result.StatusCode);

//            Assert.AreEqual("Hãy nhập email!", result.Message);
//        }

//        [Test]
//        public async Task Handle_ShouldReturn422_WhenEmailExists()
//        {
//            var existingUser = new Users
//            {
//                Id = Guid.NewGuid(),
//                Email = "nguyentungduong290403@gmail.com",
//                Phone = "0123456789",
//                Address = "Hòa Lạc, Thạch Thất",
//                FullName = "Existing User",
//                Password = "password123",
//                IsActive = true,
//                DeletedDate = null
//            };
//            _dbContext.Users.Add(existingUser);
//            await _dbContext.SaveChangesAsync();

//            var command = new RequestOtpCommand
//            {
//                Email = "nguyentungduong290403@gmail.com"
//            };

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("422", result.StatusCode);

//            Assert.AreEqual("Email này đã tồn tại!", result.Message);
//        }

//        //[Test]
//        //public async Task Handle_ShouldReturn422_WhenPhoneExists()
//        //{
//        //    var existingUser = new Users
//        //    {
//        //        Id = Guid.NewGuid(),
//        //        Email = "nguyentung290406@gmail.com",
//        //        Phone = "0964899003",
//        //        Address = "Hòa Lạc, Thạch Thất",
//        //        FullName = "Existing User",
//        //        Password = "password123",
//        //        IsActive = true,
//        //        DeletedDate = null
//        //    };
//        //    _dbContext.Users.Add(existingUser);
//        //    await _dbContext.SaveChangesAsync();

//        //    var command = new RequestOtpCommand
//        //    {
//        //        Email = "nguyentung290406@gmail.com",
//        //        Phone = "0964899003"
//        //    };

//        //    var result = await _handler.Handle(command, CancellationToken.None);

//        //    Assert.AreEqual("422", result.StatusCode);

//        //    Assert.AreEqual("Số điện thoại này đã tồn tại!", result.Message);
//        //}

//        [Test]
//        public async Task Handle_ShouldReturn200_WhenValidRequest()
//        {
//            var command = new RequestOtpCommand
//            {
//                Email = "testuser@example.com",
//                FullName = "Test User",
//                Password = "password123",
//                Phone = "0999999999",
//                Address = "123 Street",
//                Provider = AuthProvider.Local
//            };

//            _gmailSenderServiceMock.Setup(s => s.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .Returns(Task.CompletedTask);

//            _gmailSenderServiceMock.Setup(s => s.SendEmailAsync(
//                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("200", result.StatusCode);
//            Assert.AreEqual("OTP đã gửi về gmail của bạn!", result.Message);
//        }

//        [Test]
//        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
//        {
//            _gmailSenderServiceMock.Setup(s => s.InitializeAsync(It.IsAny<IWebHostEnvironment>()))
//                .ThrowsAsync(new Exception("Simulated failure"));

//            var command = new RequestOtpCommand
//            {
//                Email = "fail@example.com",
//                FullName = "Fail",
//                Password = "pass",
//                Phone = "000000000",
//                Address = "Nowhere"
//            };

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("500", result.StatusCode);
//            Assert.IsTrue(result.Message.Contains("Đã xảy ra lỗi hệ thống"));
//        }
//    }
//}