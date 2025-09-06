using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Reports.EmailReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Report
{
   public interface IReportService
    {
        Task<byte[]> ExportPdf(ExportPdfCommand request);

        Task<ResponseViewModel> sendEmail(SaveReportReceiversCommand request);

        Task<ResponseViewModel> deleteReportReceiver(DeleteReportReceiverCommand request);

        Task<PaginationSet<GetReportReceiverViewModel>> GetReportSettingsByUserId(GetReportSettingByUserIdQuery request);

    }
}
