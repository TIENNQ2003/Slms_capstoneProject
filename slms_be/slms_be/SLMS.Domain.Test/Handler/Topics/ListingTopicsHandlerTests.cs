using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using MockQueryable.Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Handler.Topic;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;
using TopicsEntity = SLMS.Entity.EntityModel.Topics;

namespace SLMS.Domain.Test.Handler.Topics
{
    [TestFixture]
    public class ListingTopicsHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<TopicsEntity>> _mockTopicRepository;
        private ListingTopicsHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockTopicRepository = new Mock<IRepository<TopicsEntity>>();
            _mockUnitOfWork.Setup(u => u.Topic).Returns(_mockTopicRepository.Object);
            _handler = new ListingTopicsHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object);
        }

        [Test]
        public async Task Handle_WithSearchAndPagination_ShouldReturnPagedResults()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topics = new List<TopicsEntity>();
            for (int i = 1; i <= 25; i++)
            {
                topics.Add(new TopicsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = $"Topic {i}",
                    CreatedDate = DateTime.UtcNow.AddDays(-i),
                    UpdatedDate = DateTime.UtcNow.AddDays(-(i/2)),
                    LastCrawlDate = DateTime.UtcNow,
                    SearchType = 1,
                    IsActive = true,
                    CreatedBy = Guid.Parse(userId),
                    TopicObjects = new List<TopicObjects>(),
                    TopicKeyWords = new List<TopicKeyWords>(),
                    TopicSettings = new List<TopicSettings>()
                });
            }

            _mockTopicRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicsEntity, bool>> expr) => topics.AsQueryable().Where(expr).BuildMock().AsQueryable());

            var request = new GetTopicsPaginationCommand
            {
                PageIndex = 2,
                PageSize = 10,
                SearchName = "Topic"
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(2);
            result.Count.Should().Be(10);
            result.TotalCount.Should().Be(25);
            result.TotalPages.Should().Be((int)Math.Ceiling(25.0 / 10));
            result.Items.Should().HaveCount(10);
            result.Items.All(t => t.Name.Contains("Topic")).Should().BeTrue();
        }

        [Test]
        public async Task Handle_WithNoResults_ShouldReturnEmpty()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topics = new List<TopicsEntity>();
            _mockTopicRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicsEntity, bool>> expr) => topics.AsQueryable().Where(expr).BuildMock().AsQueryable());

            var request = new GetTopicsPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "no-match"
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(0);
            result.Items.Should().BeEmpty();
        }

        private void SetupHttpContextForUserId(string userId)
        {
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim("userId", userId)
            };
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };
            _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(context);
        }
    }
}


