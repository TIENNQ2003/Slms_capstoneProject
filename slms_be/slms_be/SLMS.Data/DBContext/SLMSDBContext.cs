using Microsoft.EntityFrameworkCore;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Data.DBContext
{
    public class SLMSDBContext : DbContext
    {
        public SLMSDBContext(DbContextOptions<SLMSDBContext> options) : base(options) { }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Topics> Topics { get; set; }
        public virtual DbSet<Posts> Posts { get; set; }
        public virtual DbSet<Objects> Objects { get; set; }
        public virtual DbSet<TopicKeyWords> TopicKeyWords { get; set; }
        public virtual DbSet<Comments> Comments { get; set; }

        public virtual DbSet<GmailToken> GmailTokens { get; set; }

        public virtual DbSet<ConsultationForms> ConsultationForms { get; set; }
        public virtual DbSet<TopicSettings> TopicSettings { get; set; }
        public virtual DbSet<TopicObjects> TopicObjects { get; set; }
        public virtual DbSet<Notifications> Notifications { get; set; }
        public virtual DbSet<NotificationStatus> NotificationStatus { get; set; }

        public virtual DbSet<UserOtpTemps> UserOtpTemps { get; set; }
        public virtual DbSet<Settings> Settings { get; set; }
        public virtual DbSet<FacebookAccessTokens> FacebookAccessTokens { get; set; }
        
        public virtual DbSet<SystemUserSettings> SystemUserSettings { get; set; }
        public virtual DbSet<UserSettings> UserSettings { get; set; }
        public virtual DbSet<ApiKeys> ApiKeys { get; set; }
        public virtual DbSet<ApiKeyUsages> ApiKeyUsages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Posts -> Topics
            modelBuilder.Entity<Posts>()
                .HasOne(p => p.Topic)
                .WithMany(t => t.Posts)
                .HasForeignKey(p => p.TopicId)
                .OnDelete(DeleteBehavior.Restrict);

            // Posts -> Objects
            modelBuilder.Entity<Posts>()
                .HasOne(p => p.Object)
                .WithMany(t => t.Posts)
                .HasForeignKey(p => p.ObjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // TopicObjects -> Topics
            modelBuilder.Entity<TopicObjects>()
                .HasOne(to => to.Topic)
                .WithMany(t => t.TopicObjects)
                .HasForeignKey(to => to.TopicId)
                .OnDelete(DeleteBehavior.Restrict);

            // TopicObjects -> Objects
            modelBuilder.Entity<TopicObjects>()
                .HasOne(to => to.Object)
                .WithMany(t => t.TopicObjects)
                .HasForeignKey(to => to.ObjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Topics>()
                .Property(t => t.SearchType);

            // NotificationStatus: many-to-many Users <-> Notifications
            modelBuilder.Entity<NotificationStatus>()
                .HasOne(ns => ns.User)
                .WithMany(u => u.NotificationStatuses)
                .HasForeignKey(ns => ns.UserId);
            
            // UserSettings -> SystemUserSettings
            modelBuilder.Entity<UserSettings>()
                .HasOne(us => us.SystemUserSettings)
                .WithMany(sus => sus.UserSettings)
                .HasForeignKey(us => us.SystemUserSettingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NotificationStatus>()
                .HasOne(ns => ns.Notification)
                .WithMany(n => n.NotificationStatuses)
                .HasForeignKey(ns => ns.NotificationId);

            modelBuilder.Entity<ApiKeyUsages>()
                .HasOne(us => us.ApiKey)
                .WithMany(sus => sus.ApiKeyUsages)
                .HasForeignKey(us => us.ApiKeyId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
