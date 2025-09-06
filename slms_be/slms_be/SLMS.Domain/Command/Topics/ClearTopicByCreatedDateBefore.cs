using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topic;

namespace SLMS.Domain.Command.Topic
{
    public class ClearTopicByCreatedDateBefore : IRequest<ResponseViewModel>
    {
        public DateTime? Date { get; set; }
    }
}

