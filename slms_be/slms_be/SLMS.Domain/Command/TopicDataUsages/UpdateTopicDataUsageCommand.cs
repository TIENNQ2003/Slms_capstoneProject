using MediatR;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.TopicDataUsages
{
    public class UpdateTopicDataUsageCommand : IRequest<ResponseViewModel>
    {
        public List<Guid> TopicIds { get; set; }
    }
}

