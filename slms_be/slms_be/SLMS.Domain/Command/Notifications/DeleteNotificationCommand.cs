using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Domain.Command.Notifications
{
    public class DeleteNotificationCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
    }
} 