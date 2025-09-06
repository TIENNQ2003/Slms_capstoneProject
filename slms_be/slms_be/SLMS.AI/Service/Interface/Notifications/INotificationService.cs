using SLMS.AI.Command.Notifications;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.Notifications;
using SLMS.Domain.ViewModel;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Interface.Notifications
{
    public interface INotificationService
    {
        Task<ResponseViewModel> CreateNotification(CreateNotificationCommand request);
        Task<ResponseViewModel> UpdateNotification(UpdateNotificationCommand request);
        Task<ResponseViewModel> DeleteNotification(DeleteNotificationCommand request);
        Task<NotificationListViewModel> GetNotificationsByUserId(GetNotificationsByUserIdCommand request);
        Task<ResponseViewModel> UpdateNotificationReadStatus(UpdateNotificationReadStatusCommand request);
    }
} 