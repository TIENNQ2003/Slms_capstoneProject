using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Crawler.ViewModel;
using System;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawl.ViewModel;

namespace SLMS.Crawler.Handler.Notifications
{
    public class UpdateNotificationReadStatusHandler : IRequestHandler<UpdateNotificationReadStatusCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateNotificationReadStatusHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel> Handle(UpdateNotificationReadStatusCommand request, CancellationToken cancellationToken)
        {
            var status = _unitOfWork.NotificationStatus.GetQueryable(x => x.NotificationId == request.NotificationId && x.UserId == request.UserId).FirstOrDefault();
            if (status == null)
            {
                return new ResponseViewModel { StatusCode = "404", Message = "Không tìm thấy trạng thái notification cho user", Data = null };
            }
            status.IsRead = request.IsRead;
            status.ReadAt = request.ReadAt ?? (request.IsRead ? DateTime.UtcNow : (DateTime?)null);
            _unitOfWork.NotificationStatus.Update(status);
            await _unitOfWork.CommitAsync();
            return new ResponseViewModel { StatusCode = "200", Message = "Cập nhật trạng thái đọc thành công", Data = null };
        }
    }
} 