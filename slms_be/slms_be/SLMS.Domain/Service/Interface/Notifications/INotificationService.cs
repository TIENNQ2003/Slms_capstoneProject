using SLMS.Domain.Command.Notifications;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Notifications;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Notifications
{
    public interface INotificationService
    {
        Task<ResponseViewModel> CreateNotification(CreateNotificationCommand request);
        Task<ResponseViewModel> UpdateNotification(UpdateNotificationCommand request);
        Task<ResponseViewModel> DeleteNotification(DeleteNotificationCommand request);
        Task<ResponseViewModel> GetNotificationsByUserId(GetNotificationsByUserIdCommand request);
        Task<ResponseViewModel> UpdateNotificationReadStatus(UpdateNotificationReadStatusCommand request);
    }
} 