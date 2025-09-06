using MediatR;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Service.Interface.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Statistic
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IMediator _mediator;

        public StatisticsService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> GetPostsByDate(GetPostsByDateQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetCommentSentiment(GetCommentSentimentQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetPostsByTopic(GetPostsByTopicQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetPostPlatform(GetPostPlatformQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetPostInteractionsByDate(GetPostInteractionsByDateQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTopCommentedPosts(GetTopCommentedPostsQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTotalPostsAndComments(GetTotalPostsAndCommentsQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTotalPostsAndCommentsByUser(GetTotalPostsAndCommentsByUserQuery request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> GetTopObjectsByPosts(GetTopObjectsByPostsQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTopPostsByReaction(GetTopPostsByReactionQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTopTopicsByInteraction(GetTopTopicsByInteractionQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetPostSentimentByDate(GetPostSentimentByDateQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetWorldCloudByTopic(GetWorldCloudTopicQuery request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetTrendingOverview(GetTrendingOverviewQuery request)
        {
            return await _mediator.Send(request);
        }
    }
}