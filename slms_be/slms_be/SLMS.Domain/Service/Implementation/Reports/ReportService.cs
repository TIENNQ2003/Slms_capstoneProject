using MediatR;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Reports.EmailReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Reports
{
 public class ReportService : IReportService
    {
        private readonly IMediator _mediator;

        public ReportService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<byte[]> ExportPdf(ExportPdfCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> sendEmail(SaveReportReceiversCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> deleteReportReceiver(DeleteReportReceiverCommand request)
        {
            return await _mediator.Send(request);
        }


        public async Task<PaginationSet<GetReportReceiverViewModel>> GetReportSettingsByUserId(GetReportSettingByUserIdQuery request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }
    }
}
