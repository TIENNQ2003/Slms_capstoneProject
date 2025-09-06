using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Notifications
{
    public class NotificationSignalRViewModel
    {
        public Guid Id { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }
        public string MessageCode { get; set; }
        public List<string> UserIds { get; set; }
        public object Data { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
    }
} 