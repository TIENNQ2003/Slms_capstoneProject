using MediatR;
using SLMS.AI.Command.Notifications;
using SLMS.AI.Service.Interface.Notifications;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.Notifications;
using SLMS.Domain.ViewModel;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly IMediator _mediator;
        public NotificationService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> CreateNotification(CreateNotificationCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> UpdateNotification(UpdateNotificationCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> DeleteNotification(DeleteNotificationCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<NotificationListViewModel> GetNotificationsByUserId(GetNotificationsByUserIdCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> UpdateNotificationReadStatus(UpdateNotificationReadStatusCommand request)
        {
            return await _mediator.Send(request);
        }
    }
} 