using Microsoft.AspNetCore.SignalR;
using SLMS.Entity.EntityModel;
using System.Threading.Tasks;

namespace SLMS.Crawler.Services.Implementation.Notifications
{
    public class NotificationHub : Hub
    {
        public async Task SendNotificationToUser(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }
        public async Task SendNotificationToAll(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
        
    }
} 