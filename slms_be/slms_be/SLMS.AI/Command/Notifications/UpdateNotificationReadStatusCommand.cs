using MediatR;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.AI.Command.Notifications
{
    public class UpdateNotificationReadStatusCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid NotificationId { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
} 