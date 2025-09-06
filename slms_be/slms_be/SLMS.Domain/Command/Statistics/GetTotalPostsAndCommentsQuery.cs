using MediatR;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTotalPostsAndCommentsQuery : IRequest<ResponseViewModel>
    {
    }
} 