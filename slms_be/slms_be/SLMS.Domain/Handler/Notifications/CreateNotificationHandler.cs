using MediatR;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using System.Linq;
using SLMS.Domain.ViewModel.Notifications;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Handler;
using SLMS.Domain.Services.Implementation.Notifications;
using Newtonsoft.Json.Linq;
using SLMS.Domain.Command.ApiKeys;

namespace SLMS.Domain.Handler.Notifications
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
            try
            {
                var notification = new SLMS.Entity.EntityModel.Notifications
                {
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

                    var notificationStatuses = userIds.Select(userId => new NotificationStatus {
                        UserId = userId,
                        NotificationId = notification.Id,
                        IsRead = false
                    }).ToList();

                    _unitOfWork.NotificationStatus.Insert(notificationStatuses);
                    await _unitOfWork.CommitAsync();
                    var notificationVm = new NotificationViewModel
                    {
                        Id = notification.Id,
                        Title = notification.Title,
                        Message = notification.Message,
                        SentDate = notification.SentDate,
                        NotificationType = notification.NotificationType,
                        Link = notification.Link
                    };

                    var payload = new NotificationSignalRViewModel
                    {
                        StatusCode = result > 0 ? 200 : 400,
                        Message = notification.Message,
                        Title = notification.Title,
                        UserIds = userIds.Select(id => id.ToString()).ToList(),
                        Data = request.Data,
                        MessageCode = request.MessageCode,
                        NotificationType = request.NotificationType,
                        Id = notification.Id
                    };
                    Console.WriteLine($"[SignalR] Sending notification: {JsonSerializer.Serialize(payload)}");
                    if (userIds == null || !userIds.Any())
                    {
                        await _hubContext.Clients.All.SendAsync("ReceiveNotification", payload);
                    }
                    else
                    {
                        await _hubContext.Clients.All.SendAsync("ReceiveNotification", payload);
                    }
                    //else
                    //{
                    //    var userIdStrings = userIds.Select(id => id.ToString()).ToList();
                    //    await _hubContext.Clients.Users(userIdStrings).SendAsync("ReceiveNotification", payload);

                    //}
                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Tạo notification thành công",
                        Data = new
                        {
                            notification = notificationVm,
                            payload = payload
                        }
                    };
                }
                else
                {
                    return new ResponseViewModel { StatusCode = "400", Message = "Tạo notification thất bại", Data = null };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateNotificationHandler] Exception: {ex.Message}\n{ex.StackTrace}");
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Đã xảy ra lỗi: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}