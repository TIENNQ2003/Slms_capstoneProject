using Microsoft.AspNetCore.Http;
using Moq;
using MockQueryable.Moq;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Handler.Statistic;
using SLMS.Domain.Helper.Constant;
using SLMS.Domain.ViewModel.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using SLMS.Entity.EntityModel;

namespace SLMS.Tests.Domain.Handler.Statistic
{
    [TestFixture]
    public class GetPostInteractionsByDateHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<ILogger<GetPostInteractionsByDateHandler>> _mockLogger;
        private GetPostInteractionsByDateHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockLogger = new Mock<ILogger<GetPostInteractionsByDateHandler>>();

            // Giữ nguyên userId giữa claims và CreatedBy
            var fixedUserId = Guid.NewGuid();
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, fixedUserId.ToString()) }
            ));
            _mockHttpContextAccessor.Setup(x => x.HttpContext.User).Returns(claimsPrincipal);

            var topicId1 = Guid.NewGuid();
            var topicId2 = Guid.NewGuid();
            var topics = new List<Topics>
    {
        new Topics { Id = topicId1, CreatedBy = fixedUserId, IsActive = true },
        new Topics { Id = topicId2, CreatedBy = fixedUserId, IsActive = true }
    }.AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(topics.Object);

            var fixedNow = DateTime.UtcNow.Date;
            var posts = new List<Posts>
                {
                    new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = fixedNow, PostPlatform = Platform.Facebook, ReactionCount = 5, CommentCount = 3, ReshareCount = 1 },
                    new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = fixedNow, PostPlatform = Platform.Youtube, ReactionCount = 2, CommentCount = 1, ReshareCount = 0 },
                    new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = fixedNow.AddDays(-1), PostPlatform = Platform.Tiktok, ReactionCount = 10, CommentCount = 5, ReshareCount = 2 },
                }.AsQueryable().BuildMockDbSet();
            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(posts.Object);

            _handler = new GetPostInteractionsByDateHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithAggregatedData()
        {
            var fixedNow = DateTime.UtcNow.Date;
            var query = new GetPostInteractionsByDateQuery
            {
                FromDate = fixedNow.AddDays(-2),
                ToDate = fixedNow
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
            Assert.AreEqual(StatisticMessage.GET_STATISTIC_SUCCESS, result.Message);

            var data = result.Data as List<DateInteractionWithPlatforms>;
            Assert.IsNotNull(data);
            Assert.AreEqual(2, data.Count); // Two dates in range
            Assert.IsTrue(data.All(d => d.Platforms.Count == 4));
        }
        [Test]
        public async Task Handle_ShouldReturn400_WhenFromDateGreaterThanToDate()
        {
            // Arrange
            var query = new GetPostInteractionsByDateQuery
            {
                FromDate = DateTime.UtcNow.Date,
                ToDate = DateTime.UtcNow.AddDays(-1).Date
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.AreEqual("400", result.StatusCode);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionThrown()
        {
            // Arrange
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Throws(new Exception("DB error"));

            var query = new GetPostInteractionsByDateQuery
            {
                FromDate = DateTime.UtcNow.AddDays(-1),
                ToDate = DateTime.UtcNow
            };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual(StatisticMessage.STATISTIC_ERROR, result.Message);
          
        }
    }
}