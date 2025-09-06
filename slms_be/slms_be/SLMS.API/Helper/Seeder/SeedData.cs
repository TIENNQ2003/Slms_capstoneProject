using Microsoft.EntityFrameworkCore;
using SLMS.Data.DBContext;
using SLMS.Entity.EntityModel;

namespace SLMS.API.Helper.Seeder
{
    public static class SeedData
    {
        public static async Task InitializeAsync(SLMSDBContext context)
        {
            if (!context.ApiKeys.Any())
            {
                var apiKeys = new List<ApiKeys>
                {
                    new ApiKeys
                    {
                        Platform = "YouTube",
                        ApiKey = null,
                        Type = ApiKeyType.Quota,
                        QuotaLimit = 210000,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.daily,
                        Note = "Youtube scraper",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    },
                    new ApiKeys
                    {
                        Platform = "TikTok",
                        ApiKey = null,
                        Type = ApiKeyType.Request,
                        QuotaLimit = 100000,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.monthly,
                        Note = "Tiktok scraper",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    },
                    new ApiKeys
                    {
                        Platform = "Facebook",
                        ApiKey = null,
                        Type = ApiKeyType.Request,
                        QuotaLimit = 50000,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.monthly,
                        Note = "Facebook scraper",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    }
                    ,new ApiKeys
                    {
                        Platform = "Google",
                        ApiKey = null,
                        Type = ApiKeyType.Request,
                        QuotaLimit = 100000,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.monthly,
                        Note = "News scraper",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    }
                    ,new ApiKeys
                    {
                        Platform = "Apify",
                        ApiKey = null,
                        Type = ApiKeyType.Request,
                        QuotaLimit = 4875,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.monthly,
                        Note = "Apify crawl",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    }
                    ,new ApiKeys
                    {
                        Platform = "GoogleAI",
                        ApiKey = null,
                        Type = ApiKeyType.Request,
                        QuotaLimit = null,
                        QuotaUsed = 0,
                        LastCheckedAt = DateTime.Now,
                        ExpiresAt = null,
                        ResetAt = null,
                        ResetCycle = ApiKeyResetCycle.monthly,
                        Note = "Gemini",
                        PaymentLink = null,
                        UsageLink = null,
                        Status = ApikeyStatus.Exceeded,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                    }
                };
                context.ApiKeys.AddRange(apiKeys);
                await context.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("API đã có sẵn, không thực hiện seed data.");
            }
        }
    }
}