using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ApiKeys
{
    public interface IApiKeyService
    {
        public Task<ResponseViewModel> CreateApiKey(CreateApiKeysCommand request);
        public Task<ResponseViewModel> GetApiKeyById(GetApiKeysByIdCommand request);
        public Task<ResponseViewModel> UpdateApiKeyAdmin(UpdateApiKeyAdminCommand request);
        public Task<ResponseViewModel> UpdateApiKeyUser(UpdateApiKeyUserCommand request);
        public Task<ResponseViewModel> UpdateApiKeyStatus(UpdateApiKeyStatusCommand request);
        public Task<ResponseViewModel> CheckApiKeyStatus(CheckApiKeyStatusCommand request);

        public Task<ResponseViewModel> UpdateQuotaLimit(UpdateQuotaLimitCommand request);
        public Task<ResponseViewModel> DeleteApiKey(DeleteApiKeysCommand request);
        public Task<PaginationSet<SLMS.Entity.EntityModel.ApiKeys>> GetApiKeyUserPagination(GetApiKeyUserPaginationCommand request);
        public Task<PaginationSet<SLMS.Entity.EntityModel.ApiKeys>> GetApiKeyAdminPagination(GetApiKeyAdminPaginationCommand request);
    }
}
