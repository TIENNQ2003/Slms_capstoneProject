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
    public class GetReportSettingByUserIdQuery : IRequest<PaginationSet<GetReportReceiverViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

    }
}
