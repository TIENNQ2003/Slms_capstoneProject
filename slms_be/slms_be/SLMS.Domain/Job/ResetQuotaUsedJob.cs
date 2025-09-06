using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using SLMS.Entity.EntityModel;
using System;
using System.Linq;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Job
{
    public class ResetQuotaUsedJob : IJob
    {
        private readonly ILogger<ResetQuotaUsedJob> _logger;
        private readonly IServiceProvider _provider;

        public ResetQuotaUsedJob(
            ILogger<ResetQuotaUsedJob> logger,
            IServiceProvider provider)
        {
            _logger = logger;
            _provider = provider;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Executing ResetQuotaUsedJob...");

            using var scope = _provider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var now = DateTime.Now;

            var apiKeys = await unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.ExpiresAt == null || x.ExpiresAt > now)
                .ToListAsync();

            foreach (var apiKey in apiKeys)
            {
                bool shouldReset = apiKey.ResetAt == null || now >= apiKey.ResetAt;

                if (!shouldReset) continue;

                var originalQuota = apiKey.QuotaUsed;
                // Cập nhật mốc reset tiếp theo tùy theo chu kỳ
                switch (apiKey.ResetCycle)
                {
                    case ApiKeyResetCycle.daily: //daily
                        apiKey.ResetAt = now.AddDays(1);
                        break;
                    case ApiKeyResetCycle.monthly: //monthly
                        apiKey.ResetAt = new DateTime(now.Year, now.Month, 1).AddMonths(1);
                        break;
                    default:
                        apiKey.ResetAt = now.AddDays(1);
                        break;
                }

                if (apiKey.Status == ApikeyStatus.Exceeded || apiKey.Status == ApikeyStatus.Warning)
                    apiKey.Status = ApikeyStatus.OK;

                if (originalQuota > 0 || apiKey.Status != ApikeyStatus.OK)
                {
                    apiKey.QuotaUsed = 0;
                    unitOfWork.ApiKey.Update(apiKey);
                }
            }


            await unitOfWork.CommitAsync();
            _logger.LogInformation("✅ ResetQuotaUsedJob completed.");
        }
    }
}
