using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.ViewModel.Reports.EmailReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Extensions;

using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel;
namespace SLMS.Domain.Handler.Report

{

    public class GetReportSettingsByUserIdHandler : EmailSettingBaseHandler, IRequestHandler<GetReportSettingByUserIdQuery, PaginationSet<GetReportReceiverViewModel>>
    {
        public GetReportSettingsByUserIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        : base(unitOfWork, httpContextAccessor)
        {
        }

        public async Task<PaginationSet<GetReportReceiverViewModel>> Handle(GetReportSettingByUserIdQuery request, CancellationToken cancellationToken)
        {

            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var currentUserId = GetCurrentUserId();
            // lấy từ JWT token
            var settings =  _unitOfWork.ReportReceiver
                .GetQueryable(x => x.UserId.ToString() == currentUserId)
                .Include(x => x.User)
                .Where(rs => rs.IsActive == true)
                .Select(rs => new GetReportReceiverViewModel
                {
                    Id = rs.Id,
                    UserId = rs.UserId,
                    Email = rs.Email,
                    DailyEnabled = rs.DailyEnabled,
                    DailyPolicy = rs.DailyPolicy,
                    WeeklyEnabled = rs.WeeklyEnabled,
                    WeeklyPolicy = rs.WeeklyPolicy,
                    CrisisAlertEnabled = rs.CrisisAlertEnabled,
                    CrisisVolumePercent = rs.CrisisVolumePercent,
                    CrisisReachPercent = rs.CrisisReachPercent,
                    CreatedAt = rs.CreatedAt,
                    User = rs.User == null ? null : new UserDto
                    {
                        Id = rs.User.Id,
                        FullName = rs.User.FullName,
                        Email = rs.User.Email
                    }
                })
                .OrderByDescending(x => x.CreatedAt);
               
            var result = await settings.Pagination(request.PageIndex, request.PageSize);


            return result;
        }
    }

}
