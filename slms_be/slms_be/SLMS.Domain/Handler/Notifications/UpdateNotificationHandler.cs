using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel.Notifications;
using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace SLMS.Domain.Handler.Notifications
{
    public class UpdateNotificationHandler : BaseHandler, IRequestHandler<UpdateNotificationCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateNotificationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel> Handle(UpdateNotificationCommand request, CancellationToken cancellationToken)
        {
            var currentUserIdStr = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserIdStr) || !Guid.TryParse(currentUserIdStr, out Guid currentUserId))
            {
                return new ResponseViewModel { StatusCode = "400", Message = "Không xác định được user.", Data = null };
            }
            if (request.NotificationIds == null || !request.NotificationIds.Any())
            {
                return new ResponseViewModel { StatusCode = "400", Message = "Không có notification nào để cập nhật.", Data = null };
            }
            var statuses = _unitOfWork.NotificationStatus.GetQueryable(x => request.NotificationIds.Contains(x.NotificationId) && x.UserId == currentUserId).ToList();
            if (!statuses.Any())
            {
                return new ResponseViewModel { StatusCode = "404", Message = "Không tìm thấy notification nào cho user này.", Data = null };
            }
            foreach (var status in statuses)
            {
                status.IsRead = request.IsRead;
                status.ReadAt = request.ReadAt ?? (request.IsRead ? DateTime.UtcNow : (DateTime?)null);
                _unitOfWork.NotificationStatus.Update(status);
            }
            await _unitOfWork.CommitAsync();
            return new ResponseViewModel { StatusCode = "200", Message = "Cập nhật trạng thái đọc thành công", Data = null };
        }
    }
} 