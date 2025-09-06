using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.ApiKeyUsages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeyUsages
{
    public class GetApiKeyUsageStatisticHandler : ApiKeyUsageBaseHandler, IRequestHandler<GetApiKeyUsagesStatisticCommand, ResponseViewModel>
    {
        public GetApiKeyUsageStatisticHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(GetApiKeyUsagesStatisticCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    };
                }

                var apiKey = await _unitOfWork.ApiKey.GetQueryable()
                    .Where(x => x.Id == request.ApiKeyId)
                    .Select(x => new { x.Id, x.QuotaLimit, x.ApiKey })
                    .FirstOrDefaultAsync(cancellationToken);

                if (apiKey == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "API Key không tồn tại.",
                        Data = null
                    };
                }

                var query = _unitOfWork.ApiKeyUsage
                    .GetQueryable()
                    .Where(x => x.ApiKeyId == request.ApiKeyId && x.IsActive == true);

                // Xử lý khoảng thời gian
                if (!request.FromDate.HasValue && !string.IsNullOrEmpty(request.Filter))
                {
                    var now = DateTime.Now;
                    request.FromDate = request.Filter switch
                    {
                        "1h" => now.AddHours(-1),
                        "6h" => now.AddHours(-6),
                        "12h" => now.AddHours(-12),
                        "1d" => now.AddDays(-1),
                        "1w" => now.AddDays(-7),
                        "1m" => now.AddMonths(-1),
                        _ => null
                    };
                    request.ToDate = now;
                }

                if (request.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= request.FromDate.Value);

                if (request.ToDate.HasValue)
                    query = query.Where(x => x.CreatedDate <= request.ToDate.Value);

                var usages = await query
                    .OrderBy(x => x.CreatedDate)
                    .Select(x => new
                    {
                        DateTime = x.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"),
                        Queries = x.UsedUnit
                    })
                    .ToListAsync(cancellationToken);

                var totalUsed = usages.Sum(x => x.Queries);
                var peakUsage = usages.Max(x => (int?)x.Queries) ?? 0;

                double usagePercent = (apiKey.QuotaLimit.HasValue && apiKey.QuotaLimit > 0)
                    ? (double)Math.Round((decimal)totalUsed / apiKey.QuotaLimit.Value * 100, 2)
                    : 0;

                string? warning = null;
                if (usagePercent >= 100)
                    warning = "API Key đã vượt quá giới hạn quota.";
                else if (usagePercent >= 80)
                    warning = "API Key sắp đạt đến giới hạn quota.";

                var result = new
                {
                    ApiKey = apiKey.ApiKey,
                    QuotaLimit = apiKey.QuotaLimit,
                    TotalUsedUnit = totalUsed,
                    CurrentUsagePercent = usagePercent,
                    PeakUsage = peakUsage,
                    WarningMessage = warning,
                    Usages = usages
                };

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Thành công",
                    Data = result
                };

            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi xảy ra khi thống kê API.",
                    Data = ex.Message,
                };
            }
        }
    }
}
