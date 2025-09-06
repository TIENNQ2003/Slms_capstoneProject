using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeyUsages
{
    public class CreateApiKeyUsageCommand : IRequest<ResponseViewModel>
    {
        public Guid ApiKeyId { get; set; }
        public string? Endpoint { get; set; }
        public int? UsedUnit { get; set; }
    }
}
