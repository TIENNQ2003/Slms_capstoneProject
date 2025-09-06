using SLMS.Domain.Command.Notifications;
using SLMS.Crawler.ViewModel;
using System.Threading.Tasks;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Command.Notifications;
using SLMS.Crawl.ViewModel.Notifications;
using SLMS.Crawl.Command.Notifications;

namespace SLMS.Crawler.Service.Interface.Notifications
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