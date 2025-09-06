using MediatR;
using SLMS.AI.ViewModel.Notifications;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.AI.Command.Notifications
{
    public class GetNotificationsByUserIdCommand : IRequest<NotificationListViewModel>
    {
        [Required]
        public Guid UserId { get; set; }
    }
} 