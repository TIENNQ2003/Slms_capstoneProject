using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Crawl.Command.Notifications
{
    public class UpdateNotificationCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        public DateTime? SentDate { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
        public string Link { get; set; }
    }
} 