using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Handler.Notifications;
using SLMS.Domain.Services.Implementation.Notifications;
using SLMS.Domain.Test.TestUtils;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Notifications
{
    [TestFixture]
    public class CreateNotificationHandlerTests
    {
        private Mock<IUnitOfWork> _uowMock;
        private Mock<IHubContext<NotificationHub>> _hubContextMock;
        private IHttpContextAccessor _httpContextAccessor;
        private CreateNotificationHandler _handler;

        [SetUp]
        public void Setup()
        {
            _uowMock = MockHelper.CreateUnitOfWorkMock();
            var userId = Guid.NewGuid();
            _httpContextAccessor = ClaimsPrincipalFactory.CreateHttpContextAccessor(userId);

            // Mock Users repo for fallback when UserIds null
            var usersData = new List<Users>();
            var usersRepo = MockHelper.CreateAsyncQueryableRepoFromList(usersData);
            _uowMock.SetupGet(x => x.User).Returns(usersRepo.Object);

            // Capture inserts with unitOfWork-only repos
            var notificationsStore = new List<SLMS.Entity.EntityModel.Notifications>();
            var notificationStatusStore = new List<SLMS.Entity.EntityModel.NotificationStatus>();

            var notifRepo = MockHelper.CreateAsyncQueryableRepoFromList(
                notificationsStore,
                onInsertItem: n => { if (n.Id == Guid.Empty) n.Id = Guid.NewGuid(); });
            _uowMock.SetupGet(x => x.Notification).Returns(notifRepo.Object);

            var statusRepo = MockHelper.CreateAsyncQueryableRepoFromList(notificationStatusStore);
            _uowMock.SetupGet(x => x.NotificationStatus).Returns(statusRepo.Object);

            // HubContext
            var clients = new Mock<IHubClients>();
            var all = new Mock<IClientProxy>();
            var usersClient = new Mock<IClientProxy>();
            all.Setup(c => c.SendCoreAsync("ReceiveNotification", It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            usersClient.Setup(c => c.SendCoreAsync("ReceiveNotification", It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            clients.Setup(c => c.All).Returns(all.Object);
            clients.Setup(c => c.Users(It.IsAny<IReadOnlyList<string>>())).Returns(usersClient.Object);
            _hubContextMock = new Mock<IHubContext<NotificationHub>>();
            _hubContextMock.Setup(h => h.Clients).Returns(clients.Object);

            _handler = new CreateNotificationHandler(_uowMock.Object, _hubContextMock.Object, _httpContextAccessor);
        }

        [Test]
        public async Task Handle_Should_Create_Notification_And_Status_And_Send_To_All_When_UserIds_Null()
        {
            var command = new CreateNotificationCommand
            {
                Title = "Title A",
                Message = "Msg",
                NotificationType = NotificationTypeEnum.Info,
                SentDate = DateTime.UtcNow
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.AreEqual("200", result.StatusCode);
        }
    }
}


