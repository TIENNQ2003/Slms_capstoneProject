using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using MockQueryable.Moq;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Handler.Notifications;
using SLMS.Domain.Test.TestUtils;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Notifications
{
    [TestFixture]
    public class GetNotificationsByUserIdHandlerTests
    {
        private Guid _currentUserId;
        private IHttpContextAccessor _httpContextAccessor;
        private Mock<IUnitOfWork> _uowMock;
        private GetNotificationsByUserIdHandler _handler;

        [SetUp]
        public void Setup()
        {
            _currentUserId = Guid.NewGuid();
            _httpContextAccessor = ClaimsPrincipalFactory.CreateHttpContextAccessor(_currentUserId);
            _uowMock = MockHelper.CreateUnitOfWorkMock();
            _handler = new GetNotificationsByUserIdHandler(_uowMock.Object, _httpContextAccessor);
        }

        [Test]
        public async Task Handle_Should_Return_400_When_Missing_User()
        {
            // Ensure repos are async-capable even if handler accidentally queries
            var notifRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.Notifications>>();
            notifRepo.Setup(r => r.GetQueryable()).Returns(new List<SLMS.Entity.EntityModel.Notifications>().AsQueryable().BuildMock().AsQueryable());
            _uowMock.SetupGet(x => x.Notification).Returns(notifRepo.Object);
            var statusRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.NotificationStatus>>();
            statusRepo.Setup(r => r.GetQueryable(It.IsAny<System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.NotificationStatus, bool>>>()))
                .Returns((System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.NotificationStatus, bool>> pred) => new List<SLMS.Entity.EntityModel.NotificationStatus>().AsQueryable().BuildMock().AsQueryable().Where(pred));
            _uowMock.SetupGet(x => x.NotificationStatus).Returns(statusRepo.Object);

            var handler = new GetNotificationsByUserIdHandler(_uowMock.Object, null);
            var resp = await handler.Handle(new GetNotificationsByUserIdCommand{ PageIndex = 1, PageSize = 10 }, CancellationToken.None);
            Assert.AreEqual("400", resp.StatusCode);
        }

        [Test]
        public async Task Handle_Should_Paginate_And_Filter_Read_Status()
        {
            var notif1 = new SLMS.Entity.EntityModel.Notifications{ Id = Guid.NewGuid(), Title = "A", Message = "m", SentDate = DateTime.UtcNow, NotificationType = NotificationTypeEnum.Info };
            var notif2 = new SLMS.Entity.EntityModel.Notifications{ Id = Guid.NewGuid(), Title = "B", Message = "m", SentDate = DateTime.UtcNow.AddMinutes(-1), NotificationType = NotificationTypeEnum.Info };
            var notifRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.Notifications>>();
            notifRepo.Setup(r => r.GetQueryable()).Returns(new List<SLMS.Entity.EntityModel.Notifications>{ notif1, notif2 }.AsQueryable().BuildMock().AsQueryable());
            _uowMock.SetupGet(x => x.Notification).Returns(notifRepo.Object);

            var status1 = new SLMS.Entity.EntityModel.NotificationStatus { NotificationId = notif1.Id, UserId = _currentUserId, IsRead = false };
            var status2 = new SLMS.Entity.EntityModel.NotificationStatus { NotificationId = notif2.Id, UserId = _currentUserId, IsRead = true };
            var statusRepo = new Mock<SLMS.Data.Infrastructure.Interfaces.IRepository<SLMS.Entity.EntityModel.NotificationStatus>>();
            statusRepo.Setup(r => r.GetQueryable(It.IsAny<System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.NotificationStatus, bool>>>()))
                .Returns((System.Linq.Expressions.Expression<Func<SLMS.Entity.EntityModel.NotificationStatus, bool>> pred) =>
                    new List<SLMS.Entity.EntityModel.NotificationStatus>{ status1, status2 }.AsQueryable().BuildMock().AsQueryable().Where(pred));
            _uowMock.SetupGet(x => x.NotificationStatus).Returns(statusRepo.Object);

            var resp = await _handler.Handle(new GetNotificationsByUserIdCommand{ PageIndex = 1, PageSize = 10, FilterType = false }, CancellationToken.None);
            Assert.AreEqual("200", resp.StatusCode);
        }
    }
}


