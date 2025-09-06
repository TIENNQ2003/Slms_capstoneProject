using MediatR;
using SLMS.Domain.Command.ExportToExcel;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.ExportToExcel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToExcelService
{
    public class ExportToExcelService : IExportToExcelService
    {

        private readonly IMediator _mediator;

        public ExportToExcelService(IMediator mediator)
        {
            _mediator = mediator;
        }
       
        public async Task<ResponseViewModel> ExportToExcel(ExportToExcelCommand request)
        {
            return await _mediator.Send(request);
        }

       
    }
}
