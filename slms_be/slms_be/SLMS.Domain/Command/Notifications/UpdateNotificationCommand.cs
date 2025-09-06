using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SLMS.Domain.Command.Notifications
{
    public class UpdateNotificationCommand : IRequest<ResponseViewModel>
    {
        public List<Guid> NotificationIds { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
} 