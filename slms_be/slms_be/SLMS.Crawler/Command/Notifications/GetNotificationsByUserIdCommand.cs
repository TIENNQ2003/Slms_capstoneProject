using MediatR;
using SLMS.Crawl.ViewModel.Notifications;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Crawler.Command.Notifications
{
    public class GetNotificationsByUserIdCommand : IRequest<NotificationListViewModel>
    {
        [Required]
        public Guid UserId { get; set; }
    }
} 