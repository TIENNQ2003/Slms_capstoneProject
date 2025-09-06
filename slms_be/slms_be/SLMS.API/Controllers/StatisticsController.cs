 using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Service.Interface.Statistics;

namespace SLMS.API.Controllers
{
    [Authorize(Roles  = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("posts-by-date")]
        public async Task<IActionResult> GetPostsByDate([FromQuery] GetPostsByDateQuery query)
        {
            var result = await _statisticsService.GetPostsByDate(query);
            return Ok(result);
        }

        [HttpGet("comment-sentiment")]
        public async Task<IActionResult> GetCommentSentiment([FromQuery] GetCommentSentimentQuery query)
        {
            var result = await _statisticsService.GetCommentSentiment(query);
            return Ok(result);
        }

        [HttpGet("posts-by-topic")]
        public async Task<IActionResult> GetPostsByTopic([FromQuery] GetPostsByTopicQuery query)
        {
            var result = await _statisticsService.GetPostsByTopic(query);
            return Ok(result);
        }

        [HttpGet("post-platform")]
        public async Task<IActionResult> GetPostPlatform([FromQuery] GetPostPlatformQuery query)
        {
            var result = await _statisticsService.GetPostPlatform(query);
            return Ok(result);
        }

        [HttpGet("post-interactions-by-date")]
        public async Task<IActionResult> GetPostInteractionsByDate([FromQuery] GetPostInteractionsByDateQuery query)
        {
            var result = await _statisticsService.GetPostInteractionsByDate(query);
            return Ok(result);
        }

        [HttpGet("top-commented-posts")]
        public async Task<IActionResult> GetTopCommentedPosts()
        {
            var result = await _statisticsService.GetTopCommentedPosts(new GetTopCommentedPostsQuery());
            return Ok(result);
        }

        [HttpGet("total-posts-comments")]
        public async Task<IActionResult> GetTotalPostsAndComments()
        {
            var result = await _statisticsService.GetTotalPostsAndComments(new GetTotalPostsAndCommentsQuery());
            return Ok(result);
        }

        [HttpGet("total-posts-comments-by-user")]
        public async Task<IActionResult> GetTotalPostsAndCommentsByTopic([FromQuery] GetTotalPostsAndCommentsByUserQuery query)
        {
            var result = await _statisticsService.GetTotalPostsAndCommentsByUser(query);
            return Ok(result);
        }

        [HttpGet("top-objects-by-posts")]
        public async Task<IActionResult> GetTopObjectsByPosts([FromQuery] GetTopObjectsByPostsQuery query)
        {
            var result = await _statisticsService.GetTopObjectsByPosts(query);
            return Ok(result);
        }

        [HttpGet("top-posts-by-reaction")]
        public async Task<IActionResult> GetTopPostsByReaction([FromQuery] GetTopPostsByReactionQuery query)
        {
            var result = await _statisticsService.GetTopPostsByReaction(query);
            return Ok(result);
        }

        [HttpGet("top-topics-by-interaction")]
        public async Task<IActionResult> GetTopTopicsByInteraction([FromQuery] GetTopTopicsByInteractionQuery query)
        {
            var result = await _statisticsService.GetTopTopicsByInteraction(query);
            return Ok(result);
        }

        [HttpGet("post-sentiment-by-date")]
        public async Task<IActionResult> GetTopUsersByPostInteraction([FromQuery] GetPostSentimentByDateQuery query)
        {
            var result = await _statisticsService.GetPostSentimentByDate(query);
            return Ok(result);
        }

        [HttpGet("word-cloud-by-topic")]
        public async Task<IActionResult> GetWordCloudByTopic([FromQuery] GetWorldCloudTopicQuery query)
        {
            var result = await _statisticsService.GetWorldCloudByTopic(query);
            return Ok(result);
        }

        [HttpGet("trending-overview")]
        public async Task<IActionResult> GetTrendingOverview([FromQuery] GetTrendingOverviewQuery query)
        {
            var result = await _statisticsService.GetTrendingOverview(query);
            return Ok(result);
        }

    }
} 