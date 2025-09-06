using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Crawler.ViewModel;
using SLMS.Entity.EntityModel;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawl.Command.Notifications;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.Notifications;

namespace SLMS.Crawler.Handler.Notifications
{
    public class UpdateNotificationHandler : IRequestHandler<UpdateNotificationCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateNotificationHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel> Handle(UpdateNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = await _unitOfWork.Notification.GetById(request.Id);
            if (notification == null)
            {
                return new ResponseViewModel { StatusCode = "404", Message = "Notification không tồn tại", Data = null };
            }
            notification.Title = request.Title;
            notification.Message = request.Message;
            notification.SentDate = request.SentDate;
            notification.NotificationType = request.NotificationType;
            notification.Link = request.Link;
            _unitOfWork.Notification.Update(notification);
            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                var notificationVm = new NotificationViewModel {
                    Id = notification.Id,
                    Title = notification.Title,
                    Message = notification.Message,
                    SentDate = notification.SentDate,
                    NotificationType = notification.NotificationType,
                    Link = notification.Link
                };
                return new ResponseViewModel { StatusCode = "200", Message = "Cập nhật notification thành công", Data = notificationVm };
            }
            else
            {
                return new ResponseViewModel { StatusCode = "400", Message = "Cập nhật notification thất bại", Data = null };
            }
        }
    }
} 