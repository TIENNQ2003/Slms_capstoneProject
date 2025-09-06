using System.Net;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Microsoft.AspNetCore.Mvc.Testing;
using SLMS.Domain.Service.Interface.Topics;
using Microsoft.Extensions.DependencyInjection;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace SLMS.API.Tests.Controllers.Topics
{
    [TestFixture]
    public class ListingTopicsControllerTests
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
                        var svc = new Mock<ITopicService>();
                        svc.Setup(s => s.ListingTopics(It.IsAny<SLMS.Domain.Command.Topic.GetTopicsPaginationCommand>()))
                           .ReturnsAsync(new PaginationSet<TopicViewModel>{ PageIndex = 1, Count = 0, TotalCount = 0, TotalPages = 0, Items = new() });
                        services.AddSingleton(svc.Object);
                    });
                });
        }

        [TearDown]
        public void TearDown() => _factory?.Dispose();

        [Test]
        public async Task Listing_Should_Return_200()
        {
            var client = _factory.CreateClient();
            var resp = await client.GetAsync("/api/Topics/Listing?pageIndex=1&pageSize=10&searchName=");
            Assert.AreEqual(HttpStatusCode.OK, resp.StatusCode);
        }
    }
}


