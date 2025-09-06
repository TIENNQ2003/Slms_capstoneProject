using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.ApiKeys;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class GetApiKeyByIdHandler : ApiKeyBaseHandler, IRequestHandler<GetApiKeysByIdCommand, ResponseViewModel>
    {
        public GetApiKeyByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(GetApiKeysByIdCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var entity = _unitOfWork.ApiKey.GetQueryable()
                    .Include(x => x.ApiKeyUsages)
                    .Select(x => new GetApiKeyByIdViewModel
                    {
                        Id = x.Id,
                        Platform = x.Platform,
                        Type = (ApiKeyType)x.Type,
                        ApiKey = x.ApiKey,
                        LastCheckedAt = x.LastCheckedAt,
                        ExpiresAt = x.ExpiresAt,
                        ResetCycle = x.ResetCycle,
                        Note = x.Note,
                        QuotaLimit = x.QuotaLimit,
                        QuotaUsed = x.QuotaUsed,
                        CurrentUsage = (double)((x.QuotaUsed ?? 0) * 100 / (x.QuotaLimit == 0 || x.QuotaLimit == null ? 1 : x.QuotaLimit.Value)),
                        PaymentLink = x.PaymentLink,
                        UsageLink = x.UsageLink,
                        Status = (ApikeyStatus)x.Status,
                        IsActive = x.IsActive,
                        CreatedDate = x.CreatedDate,
                        ApiKeyUsages = x.ApiKeyUsages.Select(u => new ApiKeyUsageDto
                        {
                            Endpoint = u.Endpoint,
                            UsedUnit = u.UsedUnit,
                            CreatedDate = u.CreatedDate,
                            UpdatedDate = u.UpdatedDate
                        }).ToList()
                    })
                    .FirstOrDefault(x => x.Id == request.Id && x.IsActive == true);

                if (entity == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Api không tồn tại.",
                    };
                }
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Lấy thành công.",
                    Data = entity
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi khi tìm API.",
                    Data = ex.Message
                };
            }
        }
    }
}
