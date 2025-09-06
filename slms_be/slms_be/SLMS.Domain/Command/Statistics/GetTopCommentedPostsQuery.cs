using MediatR;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTopCommentedPostsQuery : IRequest<ResponseViewModel>
    {
        // Add any necessary properties for the command here
    }
} 