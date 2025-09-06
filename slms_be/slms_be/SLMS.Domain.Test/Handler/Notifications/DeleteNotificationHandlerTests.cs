using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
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
    public class DeleteNotificationHandlerTests
    {
        private Mock<IUnitOfWork> _uowMock;
        private DeleteNotificationHandler _handler;

        [SetUp]
        public void Setup()
        {
            _uowMock = MockHelper.CreateUnitOfWorkMock();
            _handler = new DeleteNotificationHandler(_uowMock.Object);
        }

        [Test]
        public async Task Handle_Should_Return_404_When_Not_Found()
        {
            var notifRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.Notifications>>();
            notifRepo.Setup(r => r.GetById(It.IsAny<Guid>(), null)).ReturnsAsync((SLMS.Entity.EntityModel.Notifications)null);
            _uowMock.SetupGet(x => x.Notification).Returns(notifRepo.Object);

            var resp = await _handler.Handle(new DeleteNotificationCommand{ Id = Guid.NewGuid() }, CancellationToken.None);
            Assert.AreEqual("404", resp.StatusCode);
        }

        [Test]
        public async Task Handle_Should_Delete_And_Commit_Success()
        {
            var id = Guid.NewGuid();
            var notification = new SLMS.Entity.EntityModel.Notifications{ Id = id };
            var notifRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.Notifications>>();
            notifRepo.Setup(r => r.GetById(id, null)).ReturnsAsync(notification);
            _uowMock.SetupGet(x => x.Notification).Returns(notifRepo.Object);

            var resp = await _handler.Handle(new DeleteNotificationCommand{ Id = id }, CancellationToken.None);
            Assert.AreEqual("200", resp.StatusCode);
        }
    }
}


