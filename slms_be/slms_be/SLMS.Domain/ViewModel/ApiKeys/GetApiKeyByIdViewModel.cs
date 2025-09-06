using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.ApiKeys
{
    public class GetApiKeyByIdViewModel
    {
        public Guid Id { get; set; }
        public string? Platform { get; set; }
        public string? ApiKey { get; set; }
        public ApiKeyType? Type { get; set; }
        public int? QuotaLimit { get; set; }
        public int? QuotaUsed { get; set; }
        public double? CurrentUsage { get; set; }
        public DateTime? LastCheckedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public ApiKeyResetCycle? ResetCycle { get; set; }
        public string? Note { get; set; }
        public string? PaymentLink { get; set; }
        public string? UsageLink { get; set; }
        public ApikeyStatus? Status { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }

        public List<ApiKeyUsageDto>? ApiKeyUsages { get; set; }
    }
    public class ApiKeyUsageDto
    {
        public string? Endpoint { get; set; }
        public int? UsedUnit { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }


}
