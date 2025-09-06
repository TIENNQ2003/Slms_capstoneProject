using MediatR;
using SLMS.Domain.ViewModel.Notifications;
using System;
using System.ComponentModel.DataAnnotations;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Notifications
{
    public class GetNotificationsByUserIdCommand : IRequest<ResponseViewModel>
    {
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
        public bool? FilterType { get; set; } 
    }
} 