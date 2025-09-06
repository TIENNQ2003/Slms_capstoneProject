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
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Handler.Topic;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;
using TopicsEntity = SLMS.Entity.EntityModel.Topics;
using TopicObjectsEntity = SLMS.Entity.EntityModel.TopicObjects;
using TopicKeyWordsEntity = SLMS.Entity.EntityModel.TopicKeyWords;
using TopicSettingsEntity = SLMS.Entity.EntityModel.TopicSettings;

namespace SLMS.Domain.Test.Handler.Topics
{
    [TestFixture]
    public class GetTopicByIdHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<TopicsEntity>> _mockTopicRepository;
        private Mock<IRepository<TopicObjectsEntity>> _mockTopicObjectRepository;
        private Mock<IRepository<TopicKeyWordsEntity>> _mockTopicKeyWordRepository;
        private Mock<IRepository<TopicSettingsEntity>> _mockTopicSettingRepository;
        private GetTopicByIdHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockTopicRepository = new Mock<IRepository<TopicsEntity>>();
            _mockTopicObjectRepository = new Mock<IRepository<TopicObjectsEntity>>();
            _mockTopicKeyWordRepository = new Mock<IRepository<TopicKeyWordsEntity>>();
            _mockTopicSettingRepository = new Mock<IRepository<TopicSettingsEntity>>();

            _mockUnitOfWork.Setup(u => u.Topic).Returns(_mockTopicRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicObject).Returns(_mockTopicObjectRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicKeyWord).Returns(_mockTopicKeyWordRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicSetting).Returns(_mockTopicSettingRepository.Object);

            _handler = new GetTopicByIdHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object);
        }

        [Test]
        public async Task Handle_WithExistingTopic_ShouldReturnTopicViewModel()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topicId = Guid.NewGuid();
            var topics = new List<TopicsEntity>
            {
                new TopicsEntity
                {
                    Id = topicId,
                    Name = "My Topic",
                    CreatedDate = DateTime.UtcNow.AddDays(-2),
                    UpdatedDate = DateTime.UtcNow.AddDays(-1),
                    LastCrawlDate = DateTime.UtcNow.AddHours(-3),
                    SearchType = 1,
                    CrawlDateFrom = DateTime.UtcNow.AddDays(-7),
                    TopicObjects = new List<TopicObjectsEntity>(),
                    TopicKeyWords = new List<TopicKeyWordsEntity>(),
                    TopicSettings = new List<TopicSettingsEntity>(),
                    IsActive = true,
                    CreatedBy = Guid.Parse(userId)
                }
            };

            var topicObjects = new List<TopicObjectsEntity>
            {
                new TopicObjectsEntity { Id = Guid.NewGuid(), TopicId = topicId, ObjectId = Guid.NewGuid(), IsActive = true },
                new TopicObjectsEntity { Id = Guid.NewGuid(), TopicId = topicId, ObjectId = Guid.NewGuid(), IsActive = true },
            };

            var topicKeywords = new List<TopicKeyWordsEntity>
            {
                new TopicKeyWordsEntity { Id = Guid.NewGuid(), TopicId = topicId, Keywords = "ai", IsActive = true },
                new TopicKeyWordsEntity { Id = Guid.NewGuid(), TopicId = topicId, Keywords = "ml", IsActive = true },
            };

            var topicSettings = new List<TopicSettingsEntity>
            {
                new TopicSettingsEntity { Id = Guid.NewGuid(), TopicId = topicId, CrawlTime = TimeSpan.FromHours(9), IsActive = true },
                new TopicSettingsEntity { Id = Guid.NewGuid(), TopicId = topicId, CrawlTime = TimeSpan.FromHours(18), IsActive = true },
            };

            _mockTopicRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicsEntity, bool>> expr) => topics.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockTopicObjectRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicObjectsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicObjectsEntity, bool>> expr) => topicObjects.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockTopicKeyWordRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicKeyWordsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicKeyWordsEntity, bool>> expr) => topicKeywords.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockTopicSettingRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicSettingsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicSettingsEntity, bool>> expr) => topicSettings.AsQueryable().Where(expr).BuildMock().AsQueryable());

            var request = new GetTopicByIdQuery { Id = topicId };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(topicId);
            result.Name.Should().Be("My Topic");
            result.ObjectIds.Should().HaveCount(2);
            result.KeywordsList.Should().HaveCount(2);
            result.SettingsList.Should().HaveCount(2);
        }

        [Test]
        public async Task Handle_TopicNotFound_ShouldReturnNull()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topics = new List<TopicsEntity>();
            _mockTopicRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicsEntity, bool>> expr) => topics.AsQueryable().Where(expr).BuildMock().AsQueryable());

            var request = new GetTopicByIdQuery { Id = Guid.NewGuid() };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeNull();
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


