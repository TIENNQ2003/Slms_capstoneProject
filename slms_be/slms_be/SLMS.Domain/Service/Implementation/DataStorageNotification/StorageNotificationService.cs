using Microsoft.EntityFrameworkCore;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Service.Interface.DataStorage;
using SLMS.Domain.Service.Interface.Notifications;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.DataStorageNotification
{
    public class StorageNotificationService
    {
        private readonly INotificationService _notificationService;
        private readonly IGmailSenderService _gmailSenderService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly SLMSDBContext _dbContext;

        public StorageNotificationService(
            SLMSDBContext dbContext,
            INotificationService notificationService,
            IGmailSenderService gmailSenderService,
            IEmailTemplateService emailTemplateService)
        {
            _dbContext = dbContext;
            _notificationService = notificationService;
            _gmailSenderService = gmailSenderService;
            _emailTemplateService = emailTemplateService;
        }

        public async Task<ResponseViewModel> SendNoticationAndEmail(CreateNotificationCommand request)
        {
            // Tạo thông báo trong hệ thống
            var createNotificationResponse = await _notificationService.CreateNotification(request);

            // Lấy danh sách user hợp lệ từ danh sách userId truyền vào
            var users = await _dbContext.Users
                .Where(x => request.UserIds.Contains(x.Id))
                .FirstOrDefaultAsync();

           

            if (users == null)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Không tìm thấy người dùng hợp lệ để gửi thông báo/email.",
                    Data = createNotificationResponse.Data
                };
            }

            var subjectEmail = "Thông báo: Dung lượng lưu trữ đang đạt đến giới hạn!";
            bool allEmailsSent = true;

          
                var emailBody = await _emailTemplateService.RenderStorageNotificationAsync(new ViewModel.StorageNotification.StorageNotificationViewModel
                {
                    UserName = users.FullName,
                         // TODO: tương tự
                });

               await _gmailSenderService.SendEmailHtmlAsync(users.Email, subjectEmail, emailBody);
               
            

            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = allEmailsSent
                    ? "Đã gửi thông báo và email thành công."
                    : "Thông báo đã được gửi, nhưng một số email gửi không thành công.",
                Data = createNotificationResponse.Data
            };
        }
    }
}