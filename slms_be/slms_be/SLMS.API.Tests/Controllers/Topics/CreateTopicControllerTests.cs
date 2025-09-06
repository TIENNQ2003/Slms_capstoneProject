using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Microsoft.AspNetCore.Mvc.Testing;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface.Topics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace SLMS.API.Tests.Controllers.Topics
{
    [TestFixture]
    public class CreateTopicControllerTests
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
                        var desc = services.SingleOrDefault(d => d.ServiceType == typeof(ITopicService));
                        if (desc != null) services.Remove(desc);
                        var topicServiceMock = new Mock<ITopicService>();
                        topicServiceMock.Setup(s => s.CreateTopicAsync(It.IsAny<CreateTopicCommand>()))
                            .ReturnsAsync(new SLMS.Domain.ViewModel.ResponseViewModel { StatusCode = "200", Message = "OK", Data = null });
                        services.AddSingleton(topicServiceMock.Object);
                    });
                });
        }

        [TearDown]
        public void TearDown()
        {
            _factory?.Dispose();
        }

        [Test]
        public async Task Create_Should_Return_200_When_Valid_Body()
        {
            var client = _factory.CreateClient();
            var cmd = new CreateTopicCommand
            {
                Name = "Topic A",
                ObjectIds = new List<Guid> { Guid.NewGuid() },
                KeywordsList = new List<string> { "kw1" },
                SettingsList = new List<SLMS.Domain.ViewModel.Topic.CreateTopicSettingViewModel> { new() { CrawlTime = new TimeSpan(1,0,0) } },
                SearchType = 1,
                CrawlDateFrom = DateTime.UtcNow.AddDays(-1),
                IsAutoCrawler = true
            };
            var resp = await client.PostAsJsonAsync("/api/Topics/CreateTopic", cmd);
            Assert.AreEqual(HttpStatusCode.OK, resp.StatusCode);
        }

        [Test]
        public async Task Create_Should_Return_400_When_Missing_Body()
        {
            var client = _factory.CreateClient();
            var req = new HttpRequestMessage(HttpMethod.Post, "/api/Topics/CreateTopic");
            req.Content = new StringContent("", System.Text.Encoding.UTF8, "application/json");
            var resp = await client.SendAsync(req);
            Assert.AreEqual(HttpStatusCode.BadRequest, resp.StatusCode);
        }
    }
}


