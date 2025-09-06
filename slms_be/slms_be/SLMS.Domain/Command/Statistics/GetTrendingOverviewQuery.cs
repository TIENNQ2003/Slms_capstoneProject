using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTrendingOverviewQuery : IRequest<ResponseViewModel>
    {
        public DateTime? FromDate { get; set; } = DateTime.UtcNow.AddDays(-30);
        public DateTime? ToDate { get; set; } = DateTime.UtcNow;
        public Guid? TopicId { get; set; }
    }
}
