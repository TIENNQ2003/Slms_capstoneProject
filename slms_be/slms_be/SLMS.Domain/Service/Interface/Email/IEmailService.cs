using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Email
{
    public interface IEmailService
    {
        public Task<ResponseViewModel> SendRevenueReportEmailAsync(RevenueReportEmailCommand request);



    }
}
