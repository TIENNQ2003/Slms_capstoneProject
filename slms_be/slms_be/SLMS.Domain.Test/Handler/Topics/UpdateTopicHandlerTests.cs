using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using MockQueryable.Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Handler.Topic;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Data.Core;
using TopicsEntity = SLMS.Entity.EntityModel.Topics;
using TopicObjectsEntity = SLMS.Entity.EntityModel.TopicObjects;
using TopicKeyWordsEntity = SLMS.Entity.EntityModel.TopicKeyWords;
using TopicSettingsEntity = SLMS.Entity.EntityModel.TopicSettings;

namespace SLMS.Domain.Test.Handler.Topics
{
    [TestFixture]
    public class UpdateTopicHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<TopicsEntity>> _mockTopicRepository;
        private Mock<IRepository<TopicObjectsEntity>> _mockTopicObjectRepository;
        private Mock<IRepository<TopicKeyWordsEntity>> _mockTopicKeyWordRepository;
        private Mock<IRepository<TopicSettingsEntity>> _mockTopicSettingRepository;
        private UpdateTopicHandler _handler;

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

            _handler = new UpdateTopicHandler(_mockUnitOfWork.Object, _mockHttpContextAccessor.Object);
        }

        [Test]
        public async Task Handle_TopicNotExist_ShouldReturn404()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            _mockTopicRepository
                .Setup(r => r.CheckExist(It.IsAny<Expression<Func<TopicsEntity, bool>>>(), It.IsAny<Ref<CheckError>>()))
                .ReturnsAsync(false);

            var request = new UpdateTopicCommand { Id = Guid.NewGuid(), Name = "NewName" };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            response.StatusCode.Should().Be("404");
        }

        [Test]
        public async Task Handle_DuplicateName_ShouldReturn422()
        {
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topicId = Guid.NewGuid();
            _mockTopicRepository
                .Setup(r => r.CheckExist(It.IsAny<Expression<Func<TopicsEntity, bool>>>(), It.IsAny<Ref<CheckError>>()))
                .ReturnsAsync(true); // exists by Id first check

            _mockTopicRepository
                .SetupSequence(r => r.CheckExist(It.IsAny<Expression<Func<TopicsEntity, bool>>>(), It.IsAny<Ref<CheckError>>()))
                .ReturnsAsync(true)  // CheckTopicExistByID
                .ReturnsAsync(true); // Duplicate name check

            var request = new UpdateTopicCommand { Id = topicId, Name = "Duplicated" };

            var response = await _handler.Handle(request, CancellationToken.None);
            response.StatusCode.Should().Be("422");
        }

        [Test]
        public async Task Handle_ValidUpdate_ShouldUpdateFieldsAndReturn200()
        {
            var userId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(userId);

            var topicId = Guid.NewGuid();
            var existingTopic = new TopicsEntity
            {
                Id = topicId,
                Name = "Old",
                CreatedBy = Guid.Parse(userId),
                IsActive = true
            };

            _mockTopicRepository
                .SetupSequence(r => r.CheckExist(It.IsAny<Expression<Func<TopicsEntity, bool>>>(), It.IsAny<Ref<CheckError>>()))
                .ReturnsAsync(true)  // CheckTopicExistByID
                .ReturnsAsync(false); // Duplicate name check

            _mockTopicRepository
                .Setup(r => r.GetById(topicId, It.IsAny<Ref<CheckError>>()))
                .ReturnsAsync(existingTopic);

            var existingObjects = new List<TopicObjectsEntity>
            {
                new TopicObjectsEntity { Id = Guid.NewGuid(), TopicId = topicId, ObjectId = Guid.NewGuid(), IsActive = true }
            };
            var existingKeywords = new List<TopicKeyWordsEntity>
            {
                new TopicKeyWordsEntity { Id = Guid.NewGuid(), TopicId = topicId, Keywords = "old", IsActive = true }
            };
            var existingSettings = new List<TopicSettingsEntity>
            {
                new TopicSettingsEntity { Id = Guid.NewGuid(), TopicId = topicId, CrawlTime = TimeSpan.FromHours(9), IsActive = true }
            };

            _mockTopicObjectRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicObjectsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicObjectsEntity, bool>> expr) => existingObjects.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockTopicKeyWordRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicKeyWordsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicKeyWordsEntity, bool>> expr) => existingKeywords.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockTopicSettingRepository
                .Setup(r => r.GetQueryable(It.IsAny<Expression<Func<TopicSettingsEntity, bool>>>() ))
                .Returns((Expression<Func<TopicSettingsEntity, bool>> expr) => existingSettings.AsQueryable().Where(expr).BuildMock().AsQueryable());

            _mockUnitOfWork
                .Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var newObjectId = Guid.NewGuid();
            var request = new UpdateTopicCommand
            {
                Id = topicId,
                Name = "New",
                SearchType = 2,
                CrawlDateFrom = DateTime.UtcNow.Date,
                IsAutoCrawler = true,
                ObjectIds = new List<Guid> { newObjectId },
                KeywordsList = new List<UpdateTopicKeywordViewModel>
                {
                    new UpdateTopicKeywordViewModel { Keyword = "newkw" }
                },
                SettingsList = new List<TopicSettingViewModel>
                {
                    new TopicSettingViewModel { CrawlTime = TimeSpan.FromHours(12) }
                }
            };

            // Act
            var response = await _handler.Handle(request, CancellationToken.None);

            // Assert
            response.StatusCode.Should().Be("200");
            existingTopic.Name.Should().Be("New");
            existingTopic.SearchType.Should().Be(2);
            existingTopic.CrawlDateFrom.Should().Be(request.CrawlDateFrom);
            existingTopic.IsAutoCrawler.Should().BeTrue();
            _mockUnitOfWork.Verify(u => u.Topic.Update(It.IsAny<TopicsEntity>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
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


