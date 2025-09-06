using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.MediaEffectSummary
{
    public class GetMediaEffectSummaryByPostIdCommand : IRequest<ResponseViewModel>
    {
        public Guid PostId { get; set; }
    }
}
