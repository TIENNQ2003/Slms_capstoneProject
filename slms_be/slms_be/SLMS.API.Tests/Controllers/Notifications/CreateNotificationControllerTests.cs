using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Service.Interface.Notifications;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace SLMS.API.Tests.Controllers.Notifications
{
    [TestFixture]
    public class CreateNotificationControllerTests
    {
        private WebApplicationFactory<SLMS.API.Program> _factory;

        [SetUp]
        public void Setup()
        {
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsPath);

            _factory = new WebApplicationFactory<SLMS.API.Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseContentRoot(Directory.GetCurrentDirectory());
                    builder.ConfigureServices(services =>
                    {
                        var desc = services.SingleOrDefault(d => d.ServiceType == typeof(INotificationService));
                        if (desc != null) services.Remove(desc);
                        var mockSvc = new Mock<INotificationService>();
                        mockSvc.Setup(s => s.CreateNotification(It.IsAny<CreateNotificationCommand>()))
                              .ReturnsAsync(new SLMS.Domain.ViewModel.ResponseViewModel{ StatusCode = "200", Message = "OK" });
                        services.AddSingleton(mockSvc.Object);
                    });
                });
        }

        [TearDown]
        public void TearDown() => _factory?.Dispose();

        [Test]
        public async Task Create_Should_Return_200()
        {
            var client = _factory.CreateClient();
            var cmd = new CreateNotificationCommand { Title = "t", Message = "m", SentDate = DateTime.UtcNow, NotificationType = SLMS.Entity.EntityModel.NotificationTypeEnum.Info };
            var resp = await client.PostAsJsonAsync("/api/Notifications/create", cmd);
            Assert.AreEqual(HttpStatusCode.OK, resp.StatusCode);
        }
    }
}


