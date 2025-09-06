using MediatR;
using SLMS.Domain.ViewModel.Topics;
using System;

namespace SLMS.Domain.Command.Topic
{
    public class GetTopicByIdQuery : IRequest<TopicViewModel>
    {
        public Guid Id { get; set; }
    }
} 