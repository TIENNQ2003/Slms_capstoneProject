using MediatR;
using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.Service.Interface.Email;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Email
{
    public class EmailService : IEmailService
    {
        private readonly IMediator _mediator;

        public EmailService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> SendRevenueReportEmailAsync(RevenueReportEmailCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
