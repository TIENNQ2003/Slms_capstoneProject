using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Handler.Statistic;
using SLMS.Domain.Helper.Constant;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.UnitTests.Handlers.Statistic
{
    [TestFixture]
    public class GetPostPlatformHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<ILogger<GetPostPlatformHandler>> _mockLogger;
        private GetPostPlatformHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockLogger = new Mock<ILogger<GetPostPlatformHandler>>();

            // fixed userId (dùng Guid để khớp với Topics.CreatedBy)
            var fixedUserId = Guid.NewGuid();
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, fixedUserId.ToString()) }
            ));
            var defaultHttpContext = new DefaultHttpContext { User = claimsPrincipal };
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(defaultHttpContext);

            // Prepare topics belonging to this user
            var topicId1 = Guid.NewGuid();
            var topicId2 = Guid.NewGuid();

            var topics = new List<Topics>
            {
                new Topics { Id = topicId1, CreatedBy = fixedUserId, IsActive = true },
                new Topics { Id = topicId2, CreatedBy = fixedUserId, IsActive = true }
            }.AsQueryable().BuildMockDbSet();

            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(topics.Object);

            // Prepare posts (dates will be set in tests if needed; here use fixedNow)
            var fixedNow = DateTime.UtcNow.Date;
            var postsList = new List<Posts>
            {
                // topic1: two facebook posts, one youtube
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = fixedNow, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = fixedNow, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = fixedNow, PostPlatform = Platform.Youtube },

                // topic2: one youtube (should be counted when no TopicId filter)
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = fixedNow.AddDays(-1), PostPlatform = Platform.Youtube }
            };

            var posts = postsList.AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            _handler = new GetPostPlatformHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn400_WhenFromDateGreaterThanToDate()
        {
            var query = new GetPostPlatformQuery
            {
                FromDate = DateTime.UtcNow.Date,
                ToDate = DateTime.UtcNow.Date.AddDays(-1)
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("400", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithPlatformCounts_WhenNoTopicId()
        {
            // Arrange: use the same fixedNow used in Setup
            var fixedNow = DateTime.UtcNow.Date;
            var query = new GetPostPlatformQuery
            {
                FromDate = fixedNow.AddDays(-2),
                ToDate = fixedNow
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual(StatisticMessage.GET_STATISTIC_SUCCESS, result.Message);

            var data = result.Data as List<PostPlatform>;
            Assert.IsNotNull(data);

            // Expect platforms: Facebook (2), Youtube (2) -> order by TotalPosts descending may vary but counts should match
            // Since we have 2 facebook on topic1 and 1 youtube on topic1 + 1 youtube on topic2 (date -1 in range),
            // expected counts: Facebook = 2, Youtube = 2
            var fb = data.SingleOrDefault(d => d.Platform == Platform.Facebook.ToString());
            var yt = data.SingleOrDefault(d => d.Platform == Platform.Youtube.ToString());

            Assert.IsNotNull(fb, "Facebook platform should exist in result");
            Assert.IsNotNull(yt, "Youtube platform should exist in result");
            Assert.AreEqual(2, fb.TotalPosts);
            Assert.AreEqual(2, yt.TotalPosts);
        }

        [Test]
        public async Task Handle_ShouldFilterByTopicId_WhenProvided()
        {
            // Arrange - pick first topic id from mocked topics
            var topicsQueryable = _mockUnitOfWork.Object.Topic.GetQueryable();
            var firstTopicId = topicsQueryable.First().Id;

            var fixedNow = DateTime.UtcNow.Date;
            var query = new GetPostPlatformQuery
            {
                TopicId = firstTopicId,
                FromDate = fixedNow.AddDays(-1),
                ToDate = fixedNow.AddDays(1)
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual(StatisticMessage.GET_STATISTIC_SUCCESS, result.Message);

            var data = result.Data as List<PostPlatform>;
            Assert.IsNotNull(data);

            // For topic1 we seeded 2 Facebook and 1 Youtube all on fixedNow -> expect Facebook=2, Youtube=1
            var fb = data.SingleOrDefault(d => d.Platform == Platform.Facebook.ToString());
            var yt = data.SingleOrDefault(d => d.Platform == Platform.Youtube.ToString());

            Assert.IsNotNull(fb);
            Assert.IsNotNull(yt);
            Assert.AreEqual(2, fb.TotalPosts);
            Assert.AreEqual(1, yt.TotalPosts);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Throws(new Exception("DB error"));

            var query = new GetPostPlatformQuery
            {
                FromDate = DateTime.UtcNow.AddDays(-1),
                ToDate = DateTime.UtcNow
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual(StatisticMessage.STATISTIC_ERROR, result.Message);

            // Verify logger.Log was called with LogLevel.Error
          
        }
    }
}