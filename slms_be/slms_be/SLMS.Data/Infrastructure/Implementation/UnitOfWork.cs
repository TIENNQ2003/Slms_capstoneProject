using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace Training.Data.Infrastructure.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        #region Private Fields
        private readonly DbContext _dbContext;
        public virtual IRepository<Users> User { get; }
        public virtual IRepository<TopicKeyWords> TopicKeyWord { get; }
        public virtual IRepository<Topics> Topic { get; }
        public virtual IRepository<Comments> Comment { get; }

        public virtual IRepository<ConsultationForms> ConsultationForm { get; }
        public virtual IRepository<Objects> Object { get; }
        public virtual IRepository<Posts> Post { get; }
        public virtual IRepository<TopicObjects> TopicObject { get; }
        public virtual IRepository<TopicSettings> TopicSetting { get; }
        public virtual IRepository<Notifications> Notification { get; }
        public virtual IRepository<NotificationStatus> NotificationStatus { get; }
        public virtual IRepository<Settings> Setting { get; }
        public virtual IRepository<ReportReceiver> ReportReceiver { get; }
        public virtual IRepository<FacebookAccessTokens> FacebookAccessToken { get; }
        public virtual IRepository<SystemUserSettings> SystemUserSetting { get; }
        public virtual IRepository<UserSettings> UserSetting { get; }
        public virtual IRepository<ApiKeys> ApiKey { get; }
        public virtual IRepository<ApiKeyUsages> ApiKeyUsage { get; }
        public virtual IRepository<TopicDataUsages> TopicDataUsage { get; }

        #endregion

        #region Constructors
        public UnitOfWork(DbContext dbContext,
            IRepository<Users> user,
            IRepository<TopicKeyWords> topicKeyword,
            IRepository<Topics> topic,
            IRepository<Comments> comment,
            IRepository<ConsultationForms> consultationForm,
            IRepository<Objects> objectEntity,
            IRepository<Posts> post,
            IRepository<TopicSettings> topicSetting,
            IRepository<TopicObjects> topicObject,
            IRepository<Notifications> notification,
            IRepository<NotificationStatus> notificationStatus,
            IRepository<Settings> setting,
            IRepository<FacebookAccessTokens> facebookAccessToken,
            IRepository<SystemUserSettings> systemUserSetting,
            IRepository<ReportReceiver> reportReceiver,
            IRepository<UserSettings> userSetting,
            IRepository<ApiKeys> apiKey,
            IRepository<ApiKeyUsages> apiKeyUsage,
            IRepository<TopicDataUsages> topicDataUsage)
        {
            _dbContext = dbContext;
            User = user;
            TopicKeyWord = topicKeyword;
            Topic = topic;
            Comment = comment;
            ConsultationForm = consultationForm;
            Object = objectEntity;
            Post = post;
            TopicObject = topicObject;
            TopicSetting = topicSetting;
            Notification = notification;
            NotificationStatus = notificationStatus;
            Setting = setting;
            FacebookAccessToken = facebookAccessToken;
            SystemUserSetting = systemUserSetting;
            ReportReceiver = reportReceiver;
            UserSetting = userSetting;
            ApiKey = apiKey;
            ApiKeyUsage = apiKeyUsage;
            TopicDataUsage = topicDataUsage;
        }
        #endregion

        #region Methods
        public IDbContextTransaction BeginTransactionScope()
        {
            return _dbContext.Database.BeginTransaction();
        }

        public int Commit()
        {
            return _dbContext.SaveChanges();
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
