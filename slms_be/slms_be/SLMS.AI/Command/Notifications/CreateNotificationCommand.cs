using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Command.Notifications
{
    public class CreateNotificationCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        public string MessageCode { get; set; }
        public DateTime? SentDate { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
        public string Link { get; set; }
        public List<Guid> UserIds { get; set; }
        public object Data { get; set; }
    }
} 