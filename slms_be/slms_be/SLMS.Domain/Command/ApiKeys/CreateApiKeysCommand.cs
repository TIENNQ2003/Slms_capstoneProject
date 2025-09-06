using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class CreateApiKeysCommand : IRequest<ResponseViewModel>
    {
        [MaxLength(100, ErrorMessage = "Nền tảng không vượt quá 100 kí tự")]
        public string Platform { get; set; }
        public string ApiKey { get; set; }
        public ApiKeyType Type { get; set; }
        public int? QuotaLimit { get; set; }
        public int? QuotaUsed { get; set; }
        public DateTime? LastCheckedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public ApiKeyResetCycle ResetCycle { get; set; }
        public string? Note { get; set; }
        public string? PaymentLink { get; set; }
        public string? UsageLink { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
