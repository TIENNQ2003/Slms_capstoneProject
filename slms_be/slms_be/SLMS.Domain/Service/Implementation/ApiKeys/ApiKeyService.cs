using MediatR;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.ApiKeys;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ApiKeys
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly IMediator _mediator;

        public ApiKeyService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> CheckApiKeyStatus(CheckApiKeyStatusCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> CreateApiKey(CreateApiKeysCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteApiKey(DeleteApiKeysCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<Entity.EntityModel.ApiKeys>> GetApiKeyAdminPagination(GetApiKeyAdminPaginationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetApiKeyById(GetApiKeysByIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<SLMS.Entity.EntityModel.ApiKeys>> GetApiKeyPagination(GetApiKeyUserPaginationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<Entity.EntityModel.ApiKeys>> GetApiKeyUserPagination(GetApiKeyUserPaginationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateApiKey(UpdateApiKeyAdminCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateApiKeyAdmin(UpdateApiKeyAdminCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateApiKeyStatus(UpdateApiKeyStatusCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateApiKeyUser(UpdateApiKeyUserCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateQuotaLimit(UpdateQuotaLimitCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
