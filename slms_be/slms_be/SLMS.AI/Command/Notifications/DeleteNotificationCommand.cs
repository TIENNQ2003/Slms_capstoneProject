using MediatR;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.AI.Command.Notifications
{
    public class DeleteNotificationCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
    }
} 