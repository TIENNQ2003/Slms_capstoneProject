using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Handler.Statistic;
using SLMS.Domain.Helper.Constant;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.UnitTests.Handlers.Statistic
{
    [TestFixture]
    public class GetPostsByDateHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<ILogger<GetPostsByDateHandler>> _mockLogger;
        private GetPostsByDateHandler _handler;
        private Guid _userId;
        private Guid _topicId1;
        private Guid _topicId2;

        [SetUp]
        public void SetUp()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockLogger = new Mock<ILogger<GetPostsByDateHandler>>();

            _userId = Guid.NewGuid();
            _topicId1 = Guid.NewGuid();
            _topicId2 = Guid.NewGuid();

            // Mock HttpContextAccessor to return fixed userId
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, _userId.ToString()) }
            ));
            var httpContext = new DefaultHttpContext { User = claimsPrincipal };
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

            // Mock Topics
            var topics = new List<Topics>
            {
                new Topics { Id = _topicId1, CreatedBy = _userId, IsActive = true },
                new Topics { Id = _topicId2, CreatedBy = _userId, IsActive = true }
            }.AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(topics.Object);

            _handler = new GetPostsByDateHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenFromDateGreaterThanToDate()
        {
            var query = new GetPostsByDateQuery
            {
                FromDate = DateTime.UtcNow,
                ToDate = DateTime.UtcNow.AddDays(-1)
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithAllTopics_WhenNoTopicIdProvided()
        {
            var today = DateTime.UtcNow.Date;

            var posts = new List<Posts>
            {
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId1, IsActive = true, PublishDate = today, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId2, IsActive = true, PublishDate = today, PostPlatform = Platform.Youtube }
            }.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            var query = new GetPostsByDateQuery
            {
                FromDate = DateTime.UtcNow.AddDays(-14),
                ToDate = today
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<DateWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(1, data.Count);
            Assert.AreEqual(2, data.First().TotalPosts);
        }

        [Test]
        public async Task Handle_ShouldReturn200_FilteredByTopicId()
        {
            var today = DateTime.UtcNow.Date;

            var posts = new List<Posts>
            {
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId1, IsActive = true, PublishDate = today, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId2, IsActive = true, PublishDate = today, PostPlatform = Platform.Youtube }
            }.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            var query = new GetPostsByDateQuery
            {
                TopicId = _topicId1,
                FromDate = today,
                ToDate = today
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<DateWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(1, data.First().TotalPosts);
            Assert.AreEqual(Platform.Facebook.ToString(), data.First().Platforms.First(p => p.PostCount > 0).Platform);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithEmptyList_WhenNoPosts()
        {
            var posts = new List<Posts>().AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            var today = DateTime.UtcNow.Date;
            var query = new GetPostsByDateQuery
            {
                FromDate = today,
                ToDate = today
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<DateWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(0, data.Count);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Throws(new Exception("DB error"));

            var today = DateTime.UtcNow.Date;
            var query = new GetPostsByDateQuery
            {
                FromDate = today,
                ToDate = today
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual(StatisticMessage.STATISTIC_ERROR, result.Message);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("[Statistic] Exception")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}