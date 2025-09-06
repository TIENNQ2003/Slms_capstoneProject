using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.CrawlerData
{
    public class CrawlerDataCommand : IRequest<ResponseViewModel>
    {
        public Guid TopicId { get; set; }
    }
}
