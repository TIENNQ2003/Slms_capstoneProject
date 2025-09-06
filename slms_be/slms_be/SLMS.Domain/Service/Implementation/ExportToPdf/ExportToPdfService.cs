using MediatR;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Service.Interface.ExportToPdf;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf
{
    public class ExportToPdfService : IExportToPdfService
    {
        private readonly IMediator _mediator;
        public ExportToPdfService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<byte[]> ExportMediaCalculation(ExportMediaCalculationCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
