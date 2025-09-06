using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topic;

namespace SLMS.Domain.Command.Topic
{
    public class ClearTopicByIdsCommand : IRequest<ResponseViewModel>
    {
        public List<Guid> TopicIds { get; set; }
    }
}

