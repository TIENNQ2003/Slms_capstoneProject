using MediatR;
using SLMS.Crawler.ViewModel;
using SLMS.Entity.EntityModel;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using System.Linq;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using SLMS.Crawler.Handler;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Services.Implementation.Notifications;
using SLMS.Crawler.Command.Notifications;
using SLMS.Crawl.ViewModel.Notifications;

namespace SLMS.Crawler.Handler.Notifications
{
    public class CreateNotificationHandler : BaseHandler, IRequestHandler<CreateNotificationCommand, ResponseViewModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub> _hubContext;
        public CreateNotificationHandler(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }
        public async Task<ResponseViewModel> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = new SLMS.Entity.EntityModel.Notifications {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Message = request.Message,
                SentDate = request.SentDate,
                NotificationType = request.NotificationType,
                Link = request.Link
            };
            _unitOfWork.Notification.Insert(notification);
            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                List<Guid> userIds = request.UserIds;
                if (userIds == null || !userIds.Any())
                {
                    userIds = _unitOfWork.User.GetQueryable().Select(u => u.Id).ToList();
                }
                var currentUserIdStr = GetCurrentUserId();
                if (!string.IsNullOrEmpty(currentUserIdStr) && Guid.TryParse(currentUserIdStr, out Guid currentUserId))
                {
                    if (userIds == null)
                        userIds = new List<Guid>();
                    if (!userIds.Contains(currentUserId))
                        userIds.Add(currentUserId);
                }
                foreach (var userId in userIds)
                {
                    var status = new NotificationStatus
                    {
                        UserId = userId,
                        NotificationId = notification.Id,
                        IsRead = false
                    };
                    _unitOfWork.NotificationStatus.Insert(status);
                }
                await _unitOfWork.CommitAsync();
                var notificationVm = new NotificationViewModel {
                    Id = notification.Id,
                    Title = notification.Title,
                    Message = notification.Message,
                    SentDate = notification.SentDate,
                    NotificationType = notification.NotificationType,
                    Link = notification.Link
                };

                var payload = new NotificationSignalRViewModel {
                    StatusCode = result > 0 ? 200 : 400,
                    Message = notification.Message,
                    Title = notification.Title,
                    UserIds = userIds.Select(id => id.ToString()).ToList(),
                    Data = request.Data,
                    //messageCode = request.MessageCode,
                    //Id = notification.Id // Thêm Id vào payload
                };
                Console.WriteLine($"[SignalR] Sending notification: {JsonSerializer.Serialize(payload)}");
                if (userIds == null || !userIds.Any())
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveNotification", payload);
                }
                else if (userIds.Count == 1)
                {
                    //await _hubContext.Clients.User(userIds[0].ToString()).SendAsync("ReceiveNotification", payload);
                    await _hubContext.Clients.All.SendAsync("ReceiveNotification", payload);
                }
                else
                {
                    var userIdStrings = userIds.Select(id => id.ToString()).ToList();
                    await _hubContext.Clients.Users(userIdStrings).SendAsync("ReceiveNotification", payload);
                }
                return new ResponseViewModel { StatusCode = "200", Message = "Tạo notification thành công", Data = notificationVm };
            }
            else
            {
                return new ResponseViewModel { StatusCode = "400", Message = "Tạo notification thất bại", Data = null };
            }
        }
    }
} 