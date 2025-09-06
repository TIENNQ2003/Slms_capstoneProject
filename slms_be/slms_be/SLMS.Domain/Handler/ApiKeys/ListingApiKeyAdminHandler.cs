using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Extensions;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class ListingApiKeyAdminHandler : ApiKeyBaseHandler, IRequestHandler<GetApiKeyAdminPaginationCommand, PaginationSet<SLMS.Entity.EntityModel.ApiKeys>>
    {
        public ListingApiKeyAdminHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<PaginationSet<Entity.EntityModel.ApiKeys>> Handle(GetApiKeyAdminPaginationCommand request, CancellationToken cancellationToken)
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
                ApiKey = x.ApiKey == null ? "" : EncryptionHelper.Decrypt(x.ApiKey, Key, IV),
                ExpiresAt = x.ExpiresAt,
                ResetCycle = x.ResetCycle,
                LastCheckedAt = x.LastCheckedAt,
                Note = x.Note,
                QuotaLimit = x.QuotaLimit,
                QuotaUsed = x.QuotaUsed,
                IsActive = x.IsActive,
                PaymentLink = x.PaymentLink,
                UsageLink = x.UsageLink,
                CreatedDate = x.CreatedDate,
            }).OrderByDescending(x => x.CreatedDate);

            var result = await query.Pagination(request.PageIndex, request.PageSize);
            return result;
        }
    }
}
