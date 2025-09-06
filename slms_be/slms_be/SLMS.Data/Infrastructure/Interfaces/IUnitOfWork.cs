using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Entity.EntityModel;
using SLMS.Data.Infrastructure.Interfaces;

namespace Training.Data.Infrastructure.Interfaces
{
    public interface IUnitOfWork
    {
        #region Repositories
        IRepository<Users> User { get; }
        IRepository<Topics> Topic { get; }
        IRepository<TopicKeyWords> TopicKeyWord { get; }
        IRepository<Objects> Object { get; }
        IRepository<Posts> Post { get; }
        IRepository<Comments> Comment { get; }

        IRepository< ConsultationForms> ConsultationForm { get; }
        IRepository<TopicObjects> TopicObject { get; }
        IRepository<TopicSettings> TopicSetting { get; }
        IRepository<Notifications> Notification { get; }
        IRepository<NotificationStatus> NotificationStatus { get; }
        IRepository<Settings> Setting { get; }
        IRepository<FacebookAccessTokens> FacebookAccessToken { get; }
        IRepository<SystemUserSettings> SystemUserSetting { get; }
        IRepository<UserSettings> UserSetting { get; }
        IRepository<ReportReceiver> ReportReceiver { get; }
        IRepository<ApiKeys> ApiKey { get; }
        IRepository<ApiKeyUsages> ApiKeyUsage { get; }
        IRepository<TopicDataUsages> TopicDataUsage { get; }
        #endregion
        #region Methods
        int Commit();
        Task<int> CommitAsync(CancellationToken cancellationToken = default(CancellationToken));
        IDbContextTransaction BeginTransactionScope();
        #endregion
    }
}
