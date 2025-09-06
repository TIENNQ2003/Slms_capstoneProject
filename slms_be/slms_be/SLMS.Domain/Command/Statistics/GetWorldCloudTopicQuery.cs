using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Statistics
{
    public class GetWorldCloudTopicQuery : IRequest<ResponseViewModel>
    {
        public Guid? TopicId { get; set; }

        public DateTime? FromDate { get; set; } = DateTime.UtcNow.Date.AddDays(-14);
        public DateTime? ToDate { get; set; } = DateTime.UtcNow.Date;

    }
}
