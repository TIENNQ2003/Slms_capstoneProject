using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.Command.Statistics;
using System.Threading.Tasks;
using SLMS.Domain.ViewModel;
using MediatR;

namespace SLMS.Domain.Service.Interface.Statistics
{
    public interface IStatisticsService
    {
        Task<ResponseViewModel> GetPostsByDate(GetPostsByDateQuery request);
        Task<ResponseViewModel> GetCommentSentiment(GetCommentSentimentQuery request);
        Task<ResponseViewModel> GetPostsByTopic(GetPostsByTopicQuery request);
        Task<ResponseViewModel> GetPostPlatform(GetPostPlatformQuery request);
        Task<ResponseViewModel> GetPostInteractionsByDate(GetPostInteractionsByDateQuery request);
        Task<ResponseViewModel> GetTopCommentedPosts(GetTopCommentedPostsQuery request);
        Task<ResponseViewModel> GetTotalPostsAndComments(GetTotalPostsAndCommentsQuery request);
        Task<ResponseViewModel> GetTotalPostsAndCommentsByUser(GetTotalPostsAndCommentsByUserQuery request);
        Task<ResponseViewModel> GetTopObjectsByPosts(GetTopObjectsByPostsQuery request);
        Task<ResponseViewModel> GetTopPostsByReaction(GetTopPostsByReactionQuery request);
        Task<ResponseViewModel> GetTopTopicsByInteraction(GetTopTopicsByInteractionQuery request);

        Task<ResponseViewModel> GetPostSentimentByDate(GetPostSentimentByDateQuery request);

        Task<ResponseViewModel> GetWorldCloudByTopic(GetWorldCloudTopicQuery request);

        Task<ResponseViewModel> GetTrendingOverview(GetTrendingOverviewQuery request);
    }
} 