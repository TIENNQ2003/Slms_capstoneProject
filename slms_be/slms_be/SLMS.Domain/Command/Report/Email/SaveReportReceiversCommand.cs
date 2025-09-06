using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Reports.EmailReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Report.Email
{
    public class SaveReportReceiversCommand : IRequest<ResponseViewModel>
    {
        public List<ReportReceiverViewModel> Receivers { get; set; } = new();
    }
}
