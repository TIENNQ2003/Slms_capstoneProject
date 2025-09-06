using MediatR;
using System;
using System.Collections.Generic;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topics;

namespace SLMS.Domain.Command.Topic
{
    public class GetTopicsPaginationCommand : IRequest<PaginationSet<TopicViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? SearchName { get; set; }
    }
} 