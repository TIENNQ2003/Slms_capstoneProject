//using System.Net;
//using System.Net.Http;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.AspNetCore.Http;
//using Moq;
//using Moq.Protected;
//using Newtonsoft.Json;
//using NUnit.Framework;
//using SLMS.Data.DBContext;
//using SLMS.Domain.Command.Auth.SignIn;
//using SLMS.Domain.Handler.Auth;
//using SLMS.Domain.ViewModel;
//using Training.Data.Infrastructure.Interfaces;

//namespace SLMS.UnitTests.Handlers.Auth
//{
//    [TestFixture]
//    public class SignInGoogleHandlerTests
//    {
//        private SignInGoogleHandler _handler;
//        private SLMSDBContext _dbContext;
//        private Mock<IUnitOfWork> _mockUnitOfWork;
//        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
//        private Mock<IConfiguration> _mockConfiguration;
//        private HttpClient _httpClient;

//        [SetUp]
//        public void Setup()
//        {
//            // Mock HttpClient để trả về user info từ Google
//            var handlerMock = new Mock<HttpMessageHandler>();
//            handlerMock.Protected()
//               .Setup<Task<HttpResponseMessage>>(
//                   "SendAsync",
//                   ItExpr.IsAny<HttpRequestMessage>(),
//                   ItExpr.IsAny<CancellationToken>()
//               )
//               .ReturnsAsync((HttpRequestMessage request, CancellationToken cancellationToken) =>
//               {
//                   // Default response nếu không setup trước
//                   return new HttpResponseMessage
//                   {
//                       StatusCode = HttpStatusCode.OK,
//                       Content = new StringContent(JsonConvert.SerializeObject(new { email = "test@example.com" }))
//                   };
//               });

//            _httpClient = new HttpClient(handlerMock.Object);

//            var options = new DbContextOptionsBuilder<SLMSDBContext>()
//                .UseInMemoryDatabase(databaseName: $"SLMSDB_{System.Guid.NewGuid()}")
//                .Options;

//            _dbContext = new SLMSDBContext(options);

//            _mockUnitOfWork = new Mock<IUnitOfWork>();
//            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
//            _mockConfiguration = new Mock<IConfiguration>();

//            _handler = new SignInGoogleHandler(
//                _mockUnitOfWork.Object,
//                _mockHttpContextAccessor.Object,
//                _mockConfiguration.Object,
//                _dbContext,
//                _httpClient
//            );
//        }

//        [Test]
//        public async Task Handle_ShouldReturn400_WhenAccessTokenIsEmpty()
//        {
//            var command = new SignInWithGoogleCommand { AccessToken = "" };

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("400", result.StatusCode);
//            Assert.AreEqual("AccessToken là bắt buộc", result.Message);
//        }

//        [Test]
//        public async Task Handle_ShouldReturn400_WhenGoogleEmailInvalid()
//        {
//            // Setup client để trả về object không có email
//            var invalidClient = new HttpClient(new MockHttpMessageHandler(new { }));
//            var handler = new SignInGoogleHandler(
//                _mockUnitOfWork.Object,
//                _mockHttpContextAccessor.Object,
//                _mockConfiguration.Object,
//                _dbContext,
//                invalidClient
//            );

//            var command = new SignInWithGoogleCommand { AccessToken = "valid-token" };

//            var result = await handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("400", result.StatusCode);
//            Assert.IsTrue(result.Message.Contains("Google token không hợp lệ"));
//        }

//        [Test]
//        public async Task Handle_ShouldReturn404_WhenUserNotExists()
//        {

//            var result = await _handler.Handle(command, CancellationToken.None);

//            Assert.AreEqual("404", result.StatusCode);

//            Assert.AreEqual("Tài khoản chưa được đăng ký. Vui lòng đăng ký trước!", result.Message);
//        }

//        //[Test]
//        //public async Task Handle_ShouldReturn200_WhenUserExists()
//        //{
//        //    // Arrange
//        //    var user = new Entity.EntityModel.Users
//        //    {
//        //        Id = Guid.NewGuid(),
//        //        Email = "duongnthe172097@fpt.edu.vn",
//        //        IsActive = true,
//        //        Address = "",
//        //        Phone = "0964899003",
//        //        Password = "",
//        //        FullName = "Test User",
//        //        DeletedDate = null
//        //    };
//        //    _dbContext.Users.Add(user);
//        //    await _dbContext.SaveChangesAsync();


//        //    var result = await _handler.Handle(command, CancellationToken.None);

//        //    Assert.AreEqual("200", result.StatusCode);
//        //    Assert.AreEqual("Đăng nhập thành công", result.Message);

//        //    var loginResponse = result.Data as dynamic;
//        //    Assert.AreEqual("duongnthe172097@fpt.edu.vn", loginResponse.Email);
//        //    Assert.IsNotNull(loginResponse.AccessToken);
//        //}

//        private class MockHttpMessageHandler : HttpMessageHandler
//        {
//            private readonly object _response;

//            public MockHttpMessageHandler(object response)
//            {
//                _response = response;
//            }

//            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
//            {
//                var json = JsonConvert.SerializeObject(_response);
//                return Task.FromResult(new HttpResponseMessage
//                {
//                    StatusCode = HttpStatusCode.OK,
//                    Content = new StringContent(json)
//                });
//            }
//        }
//    }
//}