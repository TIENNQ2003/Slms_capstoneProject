using System;
using System.Collections.Generic;
using System.Linq;
using MockQueryable.Moq;
using Microsoft.AspNetCore.SignalR;
using Moq;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Test.TestUtils
{
    public static class MockHelper
    {
        public static Mock<IUnitOfWork> CreateUnitOfWorkMock()
        {
            var uow = new Mock<IUnitOfWork>();

            uow.Setup(x => x.Commit()).Returns(1);
            uow.Setup(x => x.CommitAsync(default)).ReturnsAsync(1);

            // Generic repositories
            uow.SetupGet(x => x.User).Returns(new Mock<IRepository<Users>>().Object);
            uow.SetupGet(x => x.Topic).Returns(new Mock<IRepository<Topics>>().Object);
            uow.SetupGet(x => x.TopicKeyWord).Returns(new Mock<IRepository<TopicKeyWords>>().Object);
            uow.SetupGet(x => x.Object).Returns(new Mock<IRepository<Objects>>().Object);
            uow.SetupGet(x => x.TopicObject).Returns(new Mock<IRepository<TopicObjects>>().Object);
            uow.SetupGet(x => x.TopicSetting).Returns(new Mock<IRepository<TopicSettings>>().Object);
            uow.SetupGet(x => x.Notification).Returns(new Mock<IRepository<Notifications>>().Object);
            uow.SetupGet(x => x.NotificationStatus).Returns(new Mock<IRepository<NotificationStatus>>().Object);

            return uow;
        }

        public static Mock<IRepository<T>> CreateQueryableRepoMock<T>(IQueryable<T> source) where T : class
        {
            var repo = new Mock<IRepository<T>>();
            repo.Setup(r => r.GetQueryable()).Returns(source);
            repo.Setup(r => r.GetQueryable(It.IsAny<System.Linq.Expressions.Expression<Func<T, bool>>>() ))
                .Returns((System.Linq.Expressions.Expression<Func<T, bool>> predicate) => source.Where(predicate));
            return repo;
        }

        public static (Mock<IHubContext<SLMS.Domain.Services.Implementation.Notifications.NotificationHub>>, Mock<IClientProxy>)
            CreateHubContextMock()
        {
            var hubContext = new Mock<IHubContext<SLMS.Domain.Services.Implementation.Notifications.NotificationHub>>();
            var clients = new Mock<IHubClients>();
            var all = new Mock<IClientProxy>();
            var users = new Mock<IClientProxy>();

            clients.Setup(c => c.All).Returns(all.Object);
            clients.Setup(c => c.Users(It.IsAny<IReadOnlyList<string>>())).Returns(users.Object);
            hubContext.Setup(h => h.Clients).Returns(clients.Object);

            return (hubContext, all);
        }

        public static Mock<IRepository<T>> CreateAsyncQueryableRepoFromList<T>(
            List<T> backingStore,
            Action<T>? onInsertItem = null,
            Action<T>? onInsertRangeItem = null) where T : class
        {
            var repo = new Mock<IRepository<T>>();

            // Async-capable queryables from list
            repo.Setup(r => r.GetQueryable())
                .Returns(() => backingStore.AsQueryable().BuildMock().AsQueryable());

            repo.Setup(r => r.GetQueryable(It.IsAny<System.Linq.Expressions.Expression<Func<T, bool>>>() ))
                .Returns((System.Linq.Expressions.Expression<Func<T, bool>> predicate) =>
                    backingStore.AsQueryable().BuildMock().AsQueryable().Where(predicate));

            // Insert single
            repo.Setup(r => r.Insert(It.IsAny<T>()))
                .Callback<T>(item =>
                {
                    onInsertItem?.Invoke(item);
                    backingStore.Add(item);
                });

            // Insert range
            repo.Setup(r => r.Insert(It.IsAny<IEnumerable<T>>()))
                .Callback<IEnumerable<T>>(items =>
                {
                    foreach (var item in items)
                    {
                        onInsertRangeItem?.Invoke(item);
                        backingStore.Add(item);
                    }
                });

            return repo;
        }
    }
}


