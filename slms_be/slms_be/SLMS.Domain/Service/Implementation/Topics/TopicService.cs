using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using SLMS.Domain.ViewModel.Topic;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SLMS.Domain.Service.Interface.Topics;
using SLMS.Domain.ViewModel.Topics;

namespace SLMS.Domain.Service.Implementation.Topics
{
    public class TopicService : ITopicService
    {
        private readonly IMediator _mediator;
        public TopicService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<TopicViewModel> GetTopicByIdAsync(Guid id)
        {
            return await _mediator.Send(new GetTopicByIdQuery { Id = id });
        }

        public async Task<PaginationSet<TopicViewModel>> ListingTopics(GetTopicsPaginationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> CreateTopicAsync(CreateTopicCommand createModel)
        {
            return await _mediator.Send(createModel);
        }

        public async Task<ResponseViewModel> UpdateTopicAsync(UpdateTopicCommand updateModel)
        {
            return await _mediator.Send(updateModel);
        }

        public async Task<bool> DeleteTopicAsync(DeleteTopicCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> ClearTopicByIdsAsync(ClearTopicByIdsCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> ClearTopicByCreateBeforeAsync(ClearTopicByCreatedDateBefore request)
        {
            return await _mediator.Send(request);
        }
    }
} 