using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Service.Interface.Notifications;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Notifications;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Notifications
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
        public async Task<ResponseViewModel> GetNotificationsByUserId(GetNotificationsByUserIdCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> UpdateNotificationReadStatus(UpdateNotificationReadStatusCommand request)
        {
            return await _mediator.Send(request);
        }
    }
} 