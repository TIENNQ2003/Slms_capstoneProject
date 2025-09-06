using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class UpdateQuotaLimitCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
        public string ApiKey { get; set; }
        public int QuotaUsed { get; set; }
        public int QuotaLimit { get; set; }
        public DateTime LastCheckedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
