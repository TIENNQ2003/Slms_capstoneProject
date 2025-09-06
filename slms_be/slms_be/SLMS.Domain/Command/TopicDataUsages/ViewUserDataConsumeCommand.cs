using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;

namespace SLMS.Domain.Command.TopicDataUsages
{
    public class ViewUserDataConsumeCommand : IRequest<PaginationSet<UserDataConsumeViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? SearchName { get; set; }
    }
}

