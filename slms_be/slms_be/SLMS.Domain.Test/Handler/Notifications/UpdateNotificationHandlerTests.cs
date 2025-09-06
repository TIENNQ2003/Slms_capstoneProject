using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Handler.Notifications;
using SLMS.Domain.Test.TestUtils;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Notifications
{
    [TestFixture]
    public class UpdateNotificationHandlerTests
    {
        private Guid _currentUserId;
        private IHttpContextAccessor _httpContextAccessor;
        private Mock<IUnitOfWork> _uowMock;
        private UpdateNotificationHandler _handler;

        [SetUp]
        public void Setup()
        {
            _currentUserId = Guid.NewGuid();
            _httpContextAccessor = ClaimsPrincipalFactory.CreateHttpContextAccessor(_currentUserId);
            _uowMock = MockHelper.CreateUnitOfWorkMock();
            _handler = new UpdateNotificationHandler(_uowMock.Object, _httpContextAccessor);
        }

        [Test]
        public async Task Handle_Should_Return_400_When_No_User()
        {
            // simulate missing user by passing null accessor
            var handler = new UpdateNotificationHandler(_uowMock.Object, null);
            var resp = await handler.Handle(new UpdateNotificationCommand{ NotificationIds = new List<Guid>{ Guid.NewGuid() }, IsRead = true }, CancellationToken.None);
            Assert.AreEqual("400", resp.StatusCode);
        }

        [Test]
        public async Task Handle_Should_Return_400_When_No_Ids()
        {
            var resp = await _handler.Handle(new UpdateNotificationCommand{ NotificationIds = new List<Guid>(), IsRead = true }, CancellationToken.None);
            Assert.AreEqual("400", resp.StatusCode);
        }

        [Test]
        public async Task Handle_Should_Return_404_When_No_Status_For_User()
        {
            var statuses = new List<NotificationStatus>().AsQueryable();
            var statusRepo = MockHelper.CreateQueryableRepoMock(statuses);
            _uowMock.SetupGet(x => x.NotificationStatus).Returns(statusRepo.Object);

            var resp = await _handler.Handle(new UpdateNotificationCommand{ NotificationIds = new List<Guid>{ Guid.NewGuid() }, IsRead = true }, CancellationToken.None);
            Assert.AreEqual("404", resp.StatusCode);
        }

        [Test]
        public async Task Handle_Should_Update_Statuses_Success()
        {
            var nId1 = Guid.NewGuid();
            var nId2 = Guid.NewGuid();
            var statusesStore = new List<NotificationStatus>
            {
                new NotificationStatus { NotificationId = nId1, UserId = _currentUserId, IsRead = false },
                new NotificationStatus { NotificationId = nId2, UserId = _currentUserId, IsRead = false }
            };
            var statusRepo = MockHelper.CreateAsyncQueryableRepoFromList(statusesStore);
            statusRepo.Setup(r => r.Update(It.IsAny<NotificationStatus>()))
                .Callback<NotificationStatus>(s =>
                {
                    var found = statusesStore.First(x => x.NotificationId == s.NotificationId && x.UserId == s.UserId);
                    found.IsRead = s.IsRead;
                    found.ReadAt = s.ReadAt;
                });
            _uowMock.SetupGet(x => x.NotificationStatus).Returns(statusRepo.Object);

            var resp = await _handler.Handle(new UpdateNotificationCommand{ NotificationIds = new List<Guid>{ nId1, nId2 }, IsRead = true }, CancellationToken.None);
            Assert.AreEqual("200", resp.StatusCode);
            Assert.True(statusesStore.All(x => x.IsRead));
            Assert.True(statusesStore.All(x => x.ReadAt.HasValue));
        }
    }
}


