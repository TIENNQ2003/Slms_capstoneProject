using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Service.Interface.Email;

namespace SLMS.Domain.Handler.Report
{
    public class SaveReportReceiverHandler : BaseHandler, IRequestHandler<SaveReportReceiversCommand, ResponseViewModel>
    {
        private readonly IEmailService _emailValidator;

        public SaveReportReceiverHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
          
        }

        public async Task<ResponseViewModel> Handle(SaveReportReceiversCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = GetCurrentUserId();
            var currentUserGuid = Guid.Parse(currentUserId);

           

            var existingReceivers = await _unitOfWork.ReportReceiver
                            .GetQueryable(r => r.UserId == currentUserGuid)
                           .ToListAsync(cancellationToken);
           

            // Tạo danh sách email từ request
            var requestEmails = request.Receivers.Select(r => r.Email.ToLower()).ToList();

            // 1. Update hoặc Insert
            foreach (var newReceiver in request.Receivers)
            {
                var matched = existingReceivers.FirstOrDefault(r =>
                    r.Email.Equals(newReceiver.Email, StringComparison.OrdinalIgnoreCase));

                if (matched != null)
                {
                    // Nếu đã có → update
                    matched.DailyEnabled = newReceiver.DailyEnabled;
                    matched.DailyPolicy = newReceiver.DailyPolicy;
                    matched.WeeklyEnabled = newReceiver.WeeklyEnabled;
                    matched.WeeklyPolicy = newReceiver.WeeklyPolicy;
                    matched.CrisisAlertEnabled = newReceiver.CrisisAlertEnabled;
                    matched.CrisisVolumePercent = newReceiver.CrisisVolumePercent;
                    matched.CrisisReachPercent = newReceiver.CrisisReachPercent;
                    matched.IsActive = true;
                    matched.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    // Nếu chưa có → insert
                    _unitOfWork.ReportReceiver.Insert(new ReportReceiver
                    {
                        Id = Guid.NewGuid(),
                        UserId = currentUserGuid,
                        Email = newReceiver.Email,
                        DailyEnabled = newReceiver.DailyEnabled,
                        DailyPolicy = newReceiver.DailyPolicy,
                        WeeklyEnabled = newReceiver.WeeklyEnabled,
                        WeeklyPolicy = newReceiver.WeeklyPolicy,
                        CrisisAlertEnabled = newReceiver.CrisisAlertEnabled,
                        CrisisVolumePercent = newReceiver.CrisisVolumePercent,
                        CrisisReachPercent = newReceiver.CrisisReachPercent,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    });
                }
            }

            // 2. Soft delete các bản ghi cũ không còn trong request
            foreach (var oldReceiver in existingReceivers)
            {
                if (!requestEmails.Contains(oldReceiver.Email.ToLower()))
                {
                    oldReceiver.IsActive = false;
                    oldReceiver.UpdatedDate = DateTime.UtcNow;
                }
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Lưu cài đặt thành công!"
            };
        }

    }
}
