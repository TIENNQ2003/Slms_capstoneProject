using Microsoft.AspNetCore.Http;
using MockQueryable.Moq;
using Moq;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Handler.Posts;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Posts
{
    public class UpdatePostHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private UpdatePostHandler _handler;
        private Guid _testPostId;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            var httpContextAccessor = CreateMockHttpContextAccessor();

            // Giả dữ liệu topic của user
            var userId = httpContextAccessor.Object.HttpContext.User.FindFirst("userId")!.Value;
            var topics = new List<Entity.EntityModel.Topics>
    {
        new Entity.EntityModel.Topics
        {
            Id = Guid.NewGuid(),
            UserId = Guid.Parse(userId),
            Name = "Topic of User"
        }
    }.AsQueryable();

            var mockTopics = topics.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            _handler =
                new UpdatePostHandler(_unitOfWorkMock.Object, httpContextAccessor.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnPost_WhenPostExists()
        {
            var userId = _handler.GetType()
                .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(_handler) as IHttpContextAccessor
                ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                new SLMS.Entity.EntityModel.Posts {
                    Id = _testPostId,
                    Title = "Test Title",
                    Content = "Test Content",
                    SentimentType = Sentiment.Positive,
                    TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
                },
            }.AsQueryable();
            // Arrange
            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post
            .GetQueryable())
                .Returns(mockPosts);

            var command = new UpdatePostCommand { Id = _testPostId };

            // Act
            var result = await _handler
                .Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("201", result.StatusCode);
        }
        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotLogged()
        {
            // Arrange
            var posts = new List<SLMS.Entity.EntityModel.Posts>
    {
        new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "Post 1", IsActive = true, PublishDate = DateTime.Now }
    }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);

            // Context rỗng (no claims)
            var emptyContextAccessor = new Mock<IHttpContextAccessor>();
            emptyContextAccessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            });

            // Tạo handler mới với context rỗng
            var handler = new UpdatePostHandler(_unitOfWorkMock.Object, emptyContextAccessor.Object);
            var command = new UpdatePostCommand { Id = _testPostId };
            var result = await handler.Handle(command, CancellationToken.None);
            Assert.AreEqual("401", result.StatusCode);
        }
        [Test]
        public async Task Handle_ShouldReturn404_WhenPostDoesNotExist()
        {
            var userId = _handler.GetType()
                .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(_handler) as IHttpContextAccessor
                ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                  new SLMS.Entity.EntityModel.Posts {
                    Id = Guid.Parse("02025f8b-0f0f-4403-bd40-00a868475d8c"),
                    Title = "Test Title",
                    Content = "Test Content",
                    SentimentType = Sentiment.Positive,
                    TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
                },
            }.AsQueryable();
            // Arrange
            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post
            .GetQueryable())
                .Returns(mockPosts);

            var command = new UpdatePostCommand { Id = new Guid() };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Bài viết không tồn tại.", result.Message);
            Assert.AreEqual(command, result.Data);
        }

        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionIsThrown()
        {
            var userId = _handler.GetType()
               .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
               ?.GetValue(_handler) as IHttpContextAccessor
               ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                  new SLMS.Entity.EntityModel.Posts {
                    Id =  _testPostId,
                    Title = "Test Title",
                    Content = "Test Content",
                    SentimentType = Sentiment.Positive,
                   TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
                },
            }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post
            .GetQueryable())
                .Returns(mockPosts);

            _unitOfWorkMock
                .Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database failure"));

            var command = new UpdatePostCommand { Id = _testPostId };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.AreEqual("Có lỗi đã xảy ra khi cập nhật bài viết.", result.Message);
            Assert.IsTrue(result.Data.ToString().Contains("Database failure"));
        }
        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor()
        {
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim>
                {
                    new Claim("userId", userId)
                };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext
            {
                User = principal
            };
            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }

    }
}
