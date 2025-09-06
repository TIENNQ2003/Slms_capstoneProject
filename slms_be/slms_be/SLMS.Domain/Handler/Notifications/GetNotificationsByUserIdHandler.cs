using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.ViewModel.Notifications;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel;
using SLMS.Domain.Handler;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace SLMS.Domain.Handler.Notifications
{
    public class GetNotificationsByUserIdHandler : BaseHandler, IRequestHandler<GetNotificationsByUserIdCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetNotificationsByUserIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel> Handle(GetNotificationsByUserIdCommand request, CancellationToken cancellationToken)
        {
            var currentUserIdStr = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserIdStr))
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Không tìm thấy thông tin người dùng",
                    Data = new PaginationSet<NotificationViewModel>
                    {
                        PageIndex = request.PageIndex ?? 1,
                        Count = 0,
                        TotalCount = 0,
                        TotalPages = 0,
                        Items = new List<NotificationViewModel>()
                    }
                };
            }

            if (!Guid.TryParse(currentUserIdStr, out Guid currentUserId))
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Thông tin người dùng không hợp lệ",
                    Data = new PaginationSet<NotificationViewModel>
                    {
                        PageIndex = request.PageIndex ?? 1,
                        Count = 0,
                        TotalCount = 0,
                        TotalPages = 0,
                        Items = new List<NotificationViewModel>()
                    }
                };
            }

            request.PageIndex = request.PageIndex ?? 1;
            request.PageSize = request.PageSize ?? 10;

            var pageIndex = request.PageIndex.Value;
            var pageSize = request.PageSize.Value;

            var baseQuery = _unitOfWork.NotificationStatus.GetQueryable(x => x.UserId == currentUserId)
                .Join(
                    _unitOfWork.Notification.GetQueryable(),
                    status => status.NotificationId,
                    notification => notification.Id,
                    (status, notification) => new NotificationViewModel
                    {
                        Id = notification.Id,
                        Title = notification.Title,
                        Message = notification.Message,
                        SentDate = notification.SentDate,
                        NotificationType = notification.NotificationType,
                        Link = notification.Link,
                        IsRead = status.IsRead
                    });

            // Filter theo trạng thái đọc nếu có
            if (request.FilterType.HasValue)
            {
                baseQuery = baseQuery.Where(x => x.IsRead == request.FilterType.Value);
            }

            var query = baseQuery.OrderByDescending(x => x.SentDate);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var unreadCount = await _unitOfWork.NotificationStatus.GetQueryable(x => x.UserId == currentUserId && !x.IsRead)
                .Join(
                    _unitOfWork.Notification.GetQueryable(),
                    status => status.NotificationId,
                    notification => notification.Id,
                    (status, notification) => notification)
                .CountAsync(cancellationToken);

            var paginationResult = new PaginationSet<NotificationViewModel>
            {
                PageIndex = pageIndex,
                Count = items.Count,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                Items = items
            };

            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Lấy danh sách thông báo thành công",
                Data = new {
                    paginationResult,
                    unreadCount
                }
            };
        }
    }
} 