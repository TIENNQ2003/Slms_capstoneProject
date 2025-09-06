using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Extensions;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class ListingApiKeyUserHandler : ApiKeyBaseHandler, IRequestHandler<GetApiKeyUserPaginationCommand, PaginationSet<SLMS.Entity.EntityModel.ApiKeys>>
    {
        public ListingApiKeyUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<PaginationSet<SLMS.Entity.EntityModel.ApiKeys>> Handle(GetApiKeyUserPaginationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var apiKeys = _unitOfWork.ApiKey.GetQueryable();
            if (!string.IsNullOrWhiteSpace(request.Platform))
            {
                apiKeys = apiKeys.Where(x => x.Platform.ToLower().Equals(request.Platform.ToLower()));
            }
            var query = apiKeys.Where(x => x.IsActive == true)
            .Select(x => new SLMS.Entity.EntityModel.ApiKeys
            {
                Id = x.Id,
                Platform = x.Platform,
                Type = x.Type,
                PaymentLink = x.PaymentLink,
                UsageLink = x.UsageLink,
                ApiKey = x.ApiKey == null ? "" : EncryptionHelper.Decrypt(x.ApiKey, Key, IV),
                QuotaUsed = x.QuotaUsed,
                QuotaLimit = x.QuotaLimit,
                LastCheckedAt = x.LastCheckedAt,
                ExpiresAt = x.ExpiresAt,
                ResetCycle = x.ResetCycle,
                Note = x.Note,
                Status = x.Status,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate,
            }).OrderByDescending(x => x.CreatedDate);

            var result = await query.Pagination(request.PageIndex, request.PageSize);
            return result;
        }
    }
}
