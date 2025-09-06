using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Crawler.Service.Interface.Notifications;
using SLMS.Crawler.ViewModel;
using System.Threading.Tasks;
using SLMS.Crawler.Command.Notifications;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.Command.Notifications;
using SLMS.Crawl.ViewModel.Notifications;

namespace SLMS.Crawler.Service.Implementation.Notifications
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