using SLMS.AI.Command.ApiKeys;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Interface.ApiKey
{
    public interface IApiKeyService 
    {
        public Task<ResponseViewModel> CheckApiKeyStatus(CheckApiKeyStatusCommand request);
    }
}
