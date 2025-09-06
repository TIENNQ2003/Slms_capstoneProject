using MediatR;
using SLMS.Domain.Command.ExportToPowerpoint;
using SLMS.Domain.Service.Interface.ExportToPowerpoint;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPowerpoint
{
    public class ExportToPowerpointService : IExportToPowerpointService
    {
        private readonly IMediator _mediator;

        public ExportToPowerpointService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> ExportToPowerpoint(ExportToPowerPointCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
