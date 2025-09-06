using MediatR;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetPostInteractionsByDateQuery : IRequest<ResponseViewModel>
    {
        public DateTime? FromDate { get; set; } = DateTime.UtcNow.Date.AddDays(-14);
        public DateTime? ToDate { get; set; } = DateTime.UtcNow.Date;

        public Guid? TopicId { get; set; }
    }
} 