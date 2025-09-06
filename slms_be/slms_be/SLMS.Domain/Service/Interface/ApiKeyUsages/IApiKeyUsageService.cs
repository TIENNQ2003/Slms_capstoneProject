using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ApiKeyUsages
{
    public interface IApiKeyUsageService
    {
        public Task<ResponseViewModel> CreateApiKeyUsage(CreateApiKeyUsageCommand request);
        public Task<ResponseViewModel> GetApiKeyUsageStatistic(GetApiKeyUsagesStatisticCommand request);
    }
}
