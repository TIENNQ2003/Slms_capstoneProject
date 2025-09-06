using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public class ApiKeys : EntityBase
    {
        public string? Platform { get; set; }
        public string? ApiKey { get; set; }
        public ApiKeyType? Type { get; set; }
        public int? QuotaLimit { get; set; }
        public int? QuotaUsed { get; set; }
        public DateTime? LastCheckedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? ResetAt { get; set; }
        public ApiKeyResetCycle? ResetCycle { get; set; }
        public string? Note { get; set; }
        public string? PaymentLink { get; set; }
        public string? UsageLink { get; set; }
        public ApikeyStatus? Status { get; set; }
        public ICollection<ApiKeyUsages> ApiKeyUsages { get; set; } = new List<ApiKeyUsages>();

    }

}
