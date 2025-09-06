using MediatR;
using SLMS.Crawl.ViewModel.Notifications;
using SLMS.Crawler.Command.Notifications;
using SLMS.Domain.Command.Notifications;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler.Notifications
{
    public class GetNotificationsByUserIdHandler : IRequestHandler<GetNotificationsByUserIdCommand, NotificationListViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetNotificationsByUserIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<NotificationListViewModel> Handle(GetNotificationsByUserIdCommand request, CancellationToken cancellationToken)
        {
            var notifications = _unitOfWork.NotificationStatus.GetQueryable(x => x.UserId == request.UserId)
                .Select(x => x.Notification)
                .Distinct()
                .Select(n => new NotificationViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    SentDate = n.SentDate,
                    NotificationType = n.NotificationType,
                    Link = n.Link
                }).ToList();
            return new NotificationListViewModel { Notifications = notifications };
        }
    }
} 