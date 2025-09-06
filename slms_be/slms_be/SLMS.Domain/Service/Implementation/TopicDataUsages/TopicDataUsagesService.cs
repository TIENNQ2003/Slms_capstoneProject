using MediatR;
using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.Service.Interface.TopicDataUsages;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;

namespace SLMS.Domain.Service.Implementation.TopicDataUsages
{
    public class TopicDataUsagesService : ITopicDataUsagesService
    {
        private readonly IMediator _mediator;
        
        public TopicDataUsagesService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<PaginationSet<UserDataConsumeViewModel>> GetUserDateConsume(ViewUserDataConsumeCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<PaginationSet<TopicDataConsumeViewModel>> GetTopicDataConsume(ViewTopicDataConsumeCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<ResponseViewModel> UpdateUserDataConsumeByIds(UpdateTopicDataUsageCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}

