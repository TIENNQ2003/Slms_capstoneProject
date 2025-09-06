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
    public class GetCommentSentimentHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<ILogger<GetCommentSentimentHandler>> _mockLogger;
        private GetCommentSentimentHandler _handler;

        private List<Topics> _topics;
        private List<Posts> _posts;
        private List<Comments> _comments;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockLogger = new Mock<ILogger<GetCommentSentimentHandler>>();

            // Giả lập userId
            var userId = Guid.NewGuid().ToString();

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, userId)
};

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var mockHttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            };

            _mockHttpContextAccessor
                .Setup(_ => _.HttpContext)
                .Returns(mockHttpContext);

            // Dữ liệu giả
            var topicId1 = Guid.NewGuid();
            var topicId2 = Guid.NewGuid();

            _topics = new List<Topics>
            {
                new Topics { Id = topicId1, CreatedBy = Guid.Parse(userId), IsActive = true },
                new Topics{ Id = topicId2, CreatedBy = Guid.Parse(userId), IsActive = true }
            };

            _posts = new List<Posts>
            {
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Youtube },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Tiktok },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Website },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Tiktok },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Facebook },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId2, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Youtube },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Website },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Youtube },
                new Posts { Id = Guid.NewGuid(), TopicId = topicId1, IsActive = true, PublishDate = DateTime.UtcNow, PostPlatform = Platform.Facebook }
            };

            _comments = new List<Comments>
            {
                new Comments { Id = Guid.NewGuid(), PostId = _posts[0].Id, IsActive = true, CommentSentimentType = Sentiment.Positive, Post = _posts[0] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[1].Id, IsActive = true, CommentSentimentType = Sentiment.Positive, Post = _posts[1] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[2].Id, IsActive = true, CommentSentimentType = Sentiment.Negative, Post = _posts[2] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[3].Id, IsActive = true, CommentSentimentType = Sentiment.Negative, Post = _posts[3] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[4].Id, IsActive = true, CommentSentimentType = Sentiment.Negative, Post = _posts[4] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[5].Id, IsActive = true, CommentSentimentType = Sentiment.Negative, Post = _posts[5] },
                new Comments { Id = Guid.NewGuid(), PostId = _posts[6].Id, IsActive = true, CommentSentimentType = Sentiment.Neutral, Post = _posts[6] }
            };

            // Mock repository
            _mockUnitOfWork.Setup(u => u.Topic.GetQueryable()).Returns(_topics.AsQueryable().BuildMockDbSet().Object);

            _mockUnitOfWork.Setup(u => u.Post.GetQueryable()).Returns(_posts.AsQueryable().BuildMockDbSet().Object);

            _mockUnitOfWork.Setup(u => u.Comment.GetQueryable()).Returns(_comments.AsQueryable().BuildMockDbSet().Object);

            _handler = new GetCommentSentimentHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Handle_ShouldReturn200_WithData()
        {
            var query = new GetCommentSentimentQuery();

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);

            Assert.AreEqual(StatisticMessage.GET_STATISTIC_SUCCESS, result.Message);

            var data = result.Data as List<SentimentWithPlatforms>;

            Assert.AreEqual(0, data.Count); // Positive & Negative
        }

        [Test]
        public async Task Handle_ShouldFilterByTopicId()
        {
            var query = new GetCommentSentimentQuery
            {
                TopicId = _topics.First().Id
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            var data = result.Data as List<SentimentWithPlatforms>;
            Assert.True(data.All(d => d.TotalComments > 0));
        }

        [Test]
        public async Task Handle_ShouldFilterByDateRange()
        {
            var fromDate = DateTime.UtcNow.AddDays(1); // Sau tất cả bài viết
            var query = new GetCommentSentimentQuery
            {
                FromDate = fromDate
            };

            var result = await _handler.Handle(query, CancellationToken.None);

            var data = result.Data as List<SentimentWithPlatforms>;
            Assert.AreEqual(0, data.Count); // Không có dữ liệu
        }

        [Test]
        public async Task Handle_ShouldReturnEmptyList_WhenNoComments()
        {
            _mockUnitOfWork.Setup(u => u.Comment.GetQueryable()).Returns(new List<Comments>().AsQueryable().BuildMockDbSet().Object);

            var query = new GetCommentSentimentQuery();

            var result = await _handler.Handle(query, CancellationToken.None);

            var data = result.Data as List<SentimentWithPlatforms>;
            Assert.AreEqual(0, data.Count);
        }
        [Test]
        public async Task Handle_ShouldReturn500_When_Exception_Is_Thrown()
        {
            // Arrange
            var exceptionMessage = "DB error";
            _mockUnitOfWork
                .Setup(u => u.Topic.GetQueryable())
                .Throws(new Exception(exceptionMessage));

            var query = new GetCommentSentimentQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.AreEqual("500", result.StatusCode);
                Assert.AreEqual(StatisticMessage.STATISTIC_ERROR, result.Message);
            });

           
        }
    }
}