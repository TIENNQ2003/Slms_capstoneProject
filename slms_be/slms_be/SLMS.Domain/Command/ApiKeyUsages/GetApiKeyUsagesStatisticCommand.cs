using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeyUsages
{
    public class GetApiKeyUsagesStatisticCommand : IRequest<ResponseViewModel>
    {
        public Guid ApiKeyId { get; set; }
        public string? Filter { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

}
