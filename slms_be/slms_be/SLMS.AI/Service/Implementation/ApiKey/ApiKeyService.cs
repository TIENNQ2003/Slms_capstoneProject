using MediatR;
using SLMS.AI.Command.ApiKeys;
using SLMS.AI.Service.Interface.ApiKey;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Implementation.ApiKey
{
    public class ApiKeyService : IApiKeyService
    {
        private IMediator _mediator;
        public ApiKeyService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> CheckApiKeyStatus(CheckApiKeyStatusCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
