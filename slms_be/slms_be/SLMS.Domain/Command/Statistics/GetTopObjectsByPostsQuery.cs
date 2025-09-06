using MediatR;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTopObjectsByPostsQuery : IRequest<ResponseViewModel>
    {
        public int Number { get; set; } = 10;

        public DateTime FromDate { get; set; } = DateTime.UtcNow.AddDays(-14);

        public DateTime ToDate { get; set; } = DateTime.UtcNow;

        public Guid? TopicId { get; set; }
    }
} 