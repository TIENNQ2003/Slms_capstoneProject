using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Comments;
using SLMS.Domain.Handler.Comments;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Comments;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using MockQueryable.Moq;

namespace SLMS.Domain.Tests.Handler.Comments
{
    [TestFixture]
    public class ListingCommentByPostIdHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private ListingCommentByPostIdHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new ListingCommentByPostIdHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ReturnsPaginatedComments_WithReplies()
        {
            // Arrange
            var postId = Guid.NewGuid();

            var parentComment1 = new SLMS.Entity.EntityModel.Comments
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                Content = "Parent 1",
                CommentUserName = "User A",
                CommentDate = DateTime.UtcNow.AddHours(-2),
                ReactionCount = 5,
                ReplyCount = 1,
                IsActive = true
            };

            var reply1 = new SLMS.Entity.EntityModel.Comments
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                Content = "Reply to Parent 1",
                ParentCommentId = parentComment1.Id,
                CommentUserName = "User B",
                CommentDate = DateTime.UtcNow,
                ReactionCount = 2,
                ReplyCount = 0,
                IsActive = true
            };

            var allComments = new List<SLMS.Entity.EntityModel.Comments> { parentComment1, reply1 }.AsQueryable().BuildMockDbSet();
            var posts = new List<SLMS.Entity.EntityModel.Posts> {
                new SLMS.Entity.EntityModel.Posts { Id = postId, MediaEffectSummary = "Viral" }
            }.AsQueryable().BuildMockDbSet();

            _unitOfWorkMock.Setup(x => x.Comment.GetQueryable()).Returns(allComments.Object);
            _unitOfWorkMock.Setup(x => x.Post.GetQueryable()).Returns(posts.Object);

            var request = new GetCommentByPostCommand
            {
                PostId = postId,
                PageIndex = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual("Parent 1", result.Items[0].Content);
            Assert.AreEqual("Viral", result.Items[0].MediaEffectSummary);
            Assert.AreEqual(1, result.Items[0].Replies.Count);
            Assert.AreEqual("Reply to Parent 1", result.Items[0].Replies[0].Content);
        }

        [Test]
        public async Task Handle_ReturnsEmpty_WhenNoCommentsExist()
        {
            // Arrange
            var postId = Guid.NewGuid();

            var emptyComments = new List<SLMS.Entity.EntityModel.Comments>().AsQueryable().BuildMockDbSet();
            var emptyPosts = new List<SLMS.Entity.EntityModel.Posts>().AsQueryable().BuildMockDbSet();

            _unitOfWorkMock.Setup(x => x.Comment.GetQueryable()).Returns(emptyComments.Object);
            _unitOfWorkMock.Setup(x => x.Post.GetQueryable()).Returns(emptyPosts.Object);

            var request = new GetCommentByPostCommand
            {
                PostId = postId,
                PageIndex = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.AreEqual(0, result.Items.Count);
            Assert.AreEqual(0, result.TotalCount);
        }

        [Test]
        public async Task Handle_AppliesSentimentFilter()
        {
            // Arrange
            var postId = Guid.NewGuid();

            var comment1 = new SLMS.Entity.EntityModel.Comments
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                Content = "Positive comment",
                IsActive = true,
                CommentSentimentType = Sentiment.Positive
            };

            var comment2 = new SLMS.Entity.EntityModel.Comments
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                Content = "Negative comment",
                IsActive = true,
                CommentSentimentType = Sentiment.Negative
            };

            var comments = new List<SLMS.Entity.EntityModel.Comments> { comment1, comment2 }.AsQueryable().BuildMockDbSet();

            var posts = new List<SLMS.Entity.EntityModel.Posts> {
                new SLMS.Entity.EntityModel.Posts { Id = postId }
            }.AsQueryable().BuildMockDbSet();

            _unitOfWorkMock.Setup(x => x.Comment.GetQueryable()).Returns(comments.Object);
            _unitOfWorkMock.Setup(x => x.Post.GetQueryable()).Returns(posts.Object);

            var request = new GetCommentByPostCommand
            {
                PostId = postId,
                CommentSentiment = Sentiment.Positive,
                PageIndex = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(Sentiment.Positive, result.Items[0].CommentSentimentType);
        }
    }
}
