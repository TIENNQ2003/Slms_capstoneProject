using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using MockQueryable.Moq;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Handler.Topic;
using SLMS.Domain.Test.TestUtils;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Topics
{
    [TestFixture]
    public class DeleteTopicHandlerTests
    {
        private Guid _currentUserId;
        private IHttpContextAccessor _httpContextAccessor;
        private Mock<IUnitOfWork> _uowMock;
        private DeleteTopicHandler _handler;

        [SetUp]
        public void Setup()
        {
            _currentUserId = Guid.NewGuid();
            _httpContextAccessor = ClaimsPrincipalFactory.CreateHttpContextAccessor(_currentUserId);
            _uowMock = MockHelper.CreateUnitOfWorkMock();
            _handler = new DeleteTopicHandler(_uowMock.Object, _httpContextAccessor);
        }

        [Test]
        public async Task Handle_Should_Return_False_When_No_Topic_Deleted()
        {
            var topics = new List<SLMS.Entity.EntityModel.Topics>().AsQueryable().BuildMock().AsQueryable();
            var topicRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.Topics>>();
            topicRepo.Setup(r => r.CheckExist(It.IsAny<System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>(), null)).ReturnsAsync(false);
            _uowMock.SetupGet(x => x.Topic).Returns(topicRepo.Object);

            var ok = await _handler.Handle(new DeleteTopicCommand{ Ids = new List<Guid>{ Guid.NewGuid() } }, CancellationToken.None);
            Assert.IsFalse(ok);
        }

        [Test]
        public async Task Handle_Should_SoftDelete_Topic_And_Relations_Then_Commit()
        {
            var topicId = Guid.NewGuid();
            var topic = new SLMS.Entity.EntityModel.Topics { Id = topicId, CreatedBy = _currentUserId, IsActive = true };
            var topicsStore = new List<SLMS.Entity.EntityModel.Topics> { topic };
            var topicRepo = MockHelper.CreateAsyncQueryableRepoFromList(topicsStore);
            topicRepo.Setup(r => r.CheckExist(It.IsAny<System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>(), null)).ReturnsAsync(true);
            topicRepo.Setup(r => r.GetById(topicId, null)).ReturnsAsync(topic);
            topicRepo.Setup(r => r.Update(It.IsAny<SLMS.Entity.EntityModel.Topics>())).Callback<SLMS.Entity.EntityModel.Topics>(t =>
            {
                var found = topicsStore.First(x => x.Id == t.Id);
                found.IsActive = t.IsActive;
                found.DeletedDate = t.DeletedDate;
            });
            _uowMock.SetupGet(x => x.Topic).Returns(topicRepo.Object);

            var obj = new TopicObjects { Id = Guid.NewGuid(), TopicId = topicId, IsActive = true };
            var kw = new TopicKeyWords { Id = Guid.NewGuid(), TopicId = topicId, IsActive = true };
            var st = new TopicSettings { Id = Guid.NewGuid(), TopicId = topicId, IsActive = true };

            var objRepo = MockHelper.CreateAsyncQueryableRepoFromList(new List<TopicObjects>{ obj });
            objRepo.Setup(r => r.Update(It.IsAny<TopicObjects>())).Callback<TopicObjects>(x => obj.IsActive = x.IsActive);
            _uowMock.SetupGet(x => x.TopicObject).Returns(objRepo.Object);

            var kwRepo = MockHelper.CreateAsyncQueryableRepoFromList(new List<TopicKeyWords>{ kw });
            kwRepo.Setup(r => r.Update(It.IsAny<TopicKeyWords>())).Callback<TopicKeyWords>(x => kw.IsActive = x.IsActive);
            _uowMock.SetupGet(x => x.TopicKeyWord).Returns(kwRepo.Object);

            var stRepo = MockHelper.CreateAsyncQueryableRepoFromList(new List<TopicSettings>{ st });
            stRepo.Setup(r => r.Update(It.IsAny<TopicSettings>())).Callback<TopicSettings>(x => st.IsActive = x.IsActive);
            _uowMock.SetupGet(x => x.TopicSetting).Returns(stRepo.Object);

            var ok = await _handler.Handle(new DeleteTopicCommand{ Ids = new List<Guid>{ topicId } }, CancellationToken.None);
            Assert.IsTrue(ok);
            Assert.IsFalse(topic.IsActive);
            Assert.IsFalse(obj.IsActive);
            Assert.IsFalse(kw.IsActive);
            Assert.IsFalse(st.IsActive);
        }
    }
}


