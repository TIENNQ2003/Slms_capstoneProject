using MediatR;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTopPostsByReactionQuery : IRequest<ResponseViewModel>
    {

        public int Number { get; set; } = 10;

        public Guid? TopicId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
} 