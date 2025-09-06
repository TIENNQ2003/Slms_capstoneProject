using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;

namespace SLMS.Domain.Command.TopicDataUsages
{
    public class ViewTopicDataConsumeCommand : IRequest<PaginationSet<TopicDataConsumeViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? SearchName { get; set; }
    }
}

