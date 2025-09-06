using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Crawler.ViewModel;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Command.Notifications;
using SLMS.Crawl.ViewModel;

namespace SLMS.Crawler.Handler.Notifications
{
    public class DeleteNotificationHandler : IRequestHandler<DeleteNotificationCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteNotificationHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = await _unitOfWork.Notification.GetById(request.Id);
            if (notification == null)
            {
                return new ResponseViewModel { StatusCode = "404", Message = "Notification không tồn tại", Data = null };
            }
            _unitOfWork.Notification.Delete(notification);
            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                return new ResponseViewModel { StatusCode = "200", Message = "Xóa notification thành công", Data = null };
            }
            else
            {
                return new ResponseViewModel { StatusCode = "400", Message = "Xóa notification thất bại", Data = null };
            }
        }
    }
} 