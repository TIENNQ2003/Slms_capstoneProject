using System;
using SLMS.Entity.EntityModel;

namespace SLMS.Crawl.ViewModel.Notifications
{
    public class NotificationViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime? SentDate { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
        public string Link { get; set; }
    }
} 