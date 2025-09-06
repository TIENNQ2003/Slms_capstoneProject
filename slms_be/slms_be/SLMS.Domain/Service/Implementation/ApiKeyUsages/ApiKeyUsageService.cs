using MediatR;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.Service.Interface.ApiKeyUsages;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ApiKeyUsages
{
    public class ApiKeyUsageService : IApiKeyUsageService
    {
        private readonly IMediator _mediator;
        public ApiKeyUsageService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> CreateApiKeyUsage(CreateApiKeyUsageCommand request)
        {
          return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetApiKeyUsageStatistic(GetApiKeyUsagesStatisticCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
