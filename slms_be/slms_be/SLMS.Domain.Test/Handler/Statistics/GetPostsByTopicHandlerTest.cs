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
    public class GetPostsByTopicHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<ILogger<GetPostsByTopicHandler>> _mockLogger;
        private GetPostsByTopicHandler _handler;
        private Guid _userId;
        private Guid _topicId1;
        private Guid _topicId2;

        [SetUp]
        public void SetUp()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockLogger = new Mock<ILogger<GetPostsByTopicHandler>>();

            _userId = Guid.NewGuid();
            _topicId1 = Guid.NewGuid();
            _topicId2 = Guid.NewGuid();

            // Mock HttpContextAccessor để trả về userId cố định
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, _userId.ToString()) }
            ));
            var httpContext = new DefaultHttpContext { User = claimsPrincipal };
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

            // Mock danh sách topic
            var topics = new List<Topics>
            {
                new Topics { Id = _topicId1, UserId = _userId, Name = "Topic 1", IsActive = true },
                new Topics { Id = _topicId2, UserId = _userId, Name = "Topic 2", IsActive = true }
            }.AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(topics.Object);

            _handler = new GetPostsByTopicHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenFromDateGreaterThanToDate()
        {
            var query = new GetPostsByTopicQuery
            {
                FromDate = DateTime.UtcNow,
                ToDate = DateTime.UtcNow.AddDays(-1)
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithAllTopics_WhenNoDateProvided()
        {
            var today = DateTime.UtcNow.Date;

            var posts = new List<Posts>
            {
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId1, IsActive = true, PublishDate = today, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = _topicId2, IsActive = true, PublishDate = today, PostPlatform = Platform.Youtube }
            }.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            var query = new GetPostsByTopicQuery();

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<TopicWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(2, data.Count);
        }

        [Test]
        public async Task Handle_ShouldReturn200_FilteredByDateRange()
        {

            var today = DateTime.UtcNow.Date;
            var posts = new List<Posts>
{
    new Posts { Id = Guid.NewGuid(), TopicId = _topicId1, IsActive = true, PublishDate = today.AddHours(10), PostPlatform = Platform.Facebook },
    new Posts { Id = Guid.NewGuid(), TopicId = _topicId2, IsActive = true, PublishDate = today.AddDays(-5), PostPlatform = Platform.Youtube }
}.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            // Đảm bảo Topic mock chuẩn
            var topics = new List<Topics>
{
    new Topics { Id = _topicId1, UserId = _userId, Name = "Topic 1", IsActive = true },
    new Topics { Id = _topicId2, UserId = _userId, Name = "Topic 2", IsActive = true }
}.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(topics.Object);

            var query = new GetPostsByTopicQuery
            {
                FromDate = today.AddDays(-1),
                ToDate = today
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<TopicWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.IsTrue(data.Any(t => t.TotalPostCount > 0), "Expected at least one topic to have posts, but all had zero.");
        }


        [Test]
        public async Task Handle_ShouldReturn200_WithEmptyList_WhenNoPosts()
        {
            var posts = new List<Posts>().AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            var query = new GetPostsByTopicQuery
            {
                FromDate = DateTime.UtcNow.Date,
                ToDate = DateTime.UtcNow.Date
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            var data = result.Data as List<TopicWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(0, data.Sum(t => t.TotalPostCount));
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Throws(new Exception("DB error"));

            var query = new GetPostsByTopicQuery
            {
                FromDate = DateTime.UtcNow.Date,
                ToDate = DateTime.UtcNow.Date
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual(StatisticMessage.STATISTIC_ERROR, result.Message);

          
        }
    }
}