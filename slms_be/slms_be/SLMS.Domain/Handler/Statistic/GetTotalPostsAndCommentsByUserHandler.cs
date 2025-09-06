using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.Handler;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.Extensions.Logging;
using System.Linq;
using SLMS.Entity.EntityModel;
using Microsoft.Extensions.Hosting;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTotalPostsAndCommentsByUserHandler : BaseHandler, IRequestHandler<GetTotalPostsAndCommentsByUserQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTotalPostsAndCommentsByUserHandler> _logger;
        public GetTotalPostsAndCommentsByUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTotalPostsAndCommentsByUserHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTotalPostsAndCommentsByUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
             
                var userId = GetCurrentUserId();

                DateTime fromDate = request.FromDate ?? DateTime.UtcNow.Date.AddDays(-15);
                DateTime toDate = request.ToDate ?? DateTime.UtcNow.Date.AddDays(1);

                // Lọc topic theo user và topicId nếu có
                var topicQuery = _unitOfWork.Topic.GetQueryable()
                    .Where(t => t.UserId.ToString() == userId);

                if (request.TopicId.HasValue)
                {
                    topicQuery = topicQuery.Where(t => t.Id == request.TopicId.Value);
                }

                var topicIds = await topicQuery.Select(t => t.Id).ToListAsync(cancellationToken);

                //Truy vấn post
               var postQuery = _unitOfWork.Post.GetQueryable()
                   .Where(p =>
                       topicIds.Contains(p.TopicId) &&
                       p.IsActive &&
                       p.PublishDate >= fromDate &&
                       p.PublishDate <= toDate
                   );

                //var postQuery = _unitOfWork.Post.GetQueryable()
                //    .Where(p =>
                //        topicIds.Contains(p.TopicId) &&
                //        p.IsActive &&
                //        p.CreatedDate>= fromDate &&
                //        p.CreatedDate <= toDate
                //    );

                if (request.Platform.HasValue)
                {
                    postQuery = postQuery.Where(p => p.PostPlatform == request.Platform.Value);
                }

                // Gộp thống kê post trong 1 query duy nhất
                var postStats = await postQuery
                    .GroupBy(_ => 1)
                    .Select(g => new
                    {
                        TotalPosts = g.Count(),
                        TotalReach = g.Sum(p => p.ViewCount ?? 0),
                        TotalReactions = g.Sum(p => p.ReactionCount ?? 0),
                        PositiveMentions = g.Count(p => p.SentimentType == Sentiment.Positive),
                        NegativeMentions = g.Count(p => p.SentimentType == Sentiment.Negative),
                        SocialMentions = g.Count(p =>
                            p.PostPlatform == Platform.Facebook ||
                            p.PostPlatform == Platform.Tiktok ||
                            p.PostPlatform == Platform.Youtube ||
                            p.PostPlatform == Platform.Website),
                        UserGenerated = g.Count(p => p.ObjectId != null)
                    })
                    .FirstOrDefaultAsync(cancellationToken) ?? new
                    {
                        TotalPosts = 0,
                        TotalReach = 0,
                        TotalReactions = 0,
                        PositiveMentions = 0,
                        NegativeMentions = 0,
                        SocialMentions = 0,
                        UserGenerated = 0
                    };

                // Truy vấn comment: dùng subquery để không cần lấy postIds
                var totalComments = await _unitOfWork.Comment.GetQueryable()
                    .Where(c =>
                        c.IsActive &&
                        c.CommentDate >= fromDate &&
                        c.CommentDate <= toDate &&
                        postQuery.Any(p => p.Id == c.PostId))
                    .CountAsync(cancellationToken);

                // Tính toán AVE và các chỉ số phụ
                var nonSocialMentions = postStats.TotalPosts - postStats.SocialMentions;

                var socialReach = postStats.SocialMentions > 0
                    ? await postQuery
                        .Where(p =>
                            p.PostPlatform == Platform.Facebook ||
                            p.PostPlatform == Platform.Tiktok ||
                            p.PostPlatform == Platform.Youtube ||
                            p.PostPlatform == Platform.Website)
                        .SumAsync(p => p.ViewCount ?? 0, cancellationToken)
                    : 0;

                var nonSocialReach = postStats.TotalReach - socialReach;

                var ave = postStats.TotalReach * 0.07m; // ước lượng giá trị truyền thông

                var dailyStats = await GetDailyStats(postQuery, fromDate, toDate, cancellationToken);

                var averagePresenceScore = postStats.TotalPosts > 0
                       ? (decimal)postStats.TotalReach / postStats.TotalPosts
                       : 0;

                var result = new TotalPostsAndCommentsViewModel
                {
                    TotalPosts = postStats.TotalPosts,
                    TotalComments = totalComments,
                    TotalReach = postStats.TotalReach,
                    PositiveMentions = postStats.PositiveMentions,
                    NegativeMentions = postStats.NegativeMentions,
                    SocialMentions = postStats.SocialMentions,
                    NonSocialMentions = nonSocialMentions,
                    SocialReach = socialReach,
                    NonSocialReach = nonSocialReach,
                    TotalReactions = postStats.TotalReactions,
                    UserGeneratedContent = postStats.UserGenerated,
                    AVE = ave,
                    AveragePresenceScore = averagePresenceScore,
                    DailyStats = dailyStats
                };

                return Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception in GetTotalPostsAndCommentsByUserHandler");
                return Error();
            }
        }


        private async Task<List<DailyStatViewModel>> GetDailyStats(IQueryable<SLMS.Entity.EntityModel.Posts> postQuery, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            // Tạo danh sách tất cả các ngày trong khoảng thời gian
            var dateRange = new List<DateTime>();
            for (var date = fromDate.Date; date < toDate.Date; date = date.AddDays(1))
            {
                dateRange.Add(date);
            }


            var postIds = await postQuery.Select(p => p.Id).ToListAsync(cancellationToken);
            // Thống kê posts theo ngày
            var dailyPostStats = await postQuery
                  .Where(p => postIds.Contains(p.Id))
                .GroupBy(p => p.PublishDate.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalPosts = g.Count(),
                    TotalReach = g.Sum(p => p.ViewCount ?? 0),
                    TotalReactions = g.Sum(p => p.ReactionCount ?? 0),
                    PositiveMentions = g.Count(p => p.SentimentType == Sentiment.Positive),
                    NegativeMentions = g.Count(p => p.SentimentType == Sentiment.Negative),
                    SocialMentions = g.Count(p =>
                        p.PostPlatform == Platform.Facebook ||
                        p.PostPlatform == Platform.Tiktok ||
                        p.PostPlatform == Platform.Youtube ||
                        p.PostPlatform == Platform.Website),
                    UserGeneratedContent = g.Count(p => p.ObjectId != null)
                })
                .ToListAsync(cancellationToken);

            // Thống kê comments theo ngày
            var dailyCommentStats = await _unitOfWork.Comment.GetQueryable()
                .Where(c =>
                    c.IsActive &&
                    c.CommentDate >= fromDate &&
                    c.CommentDate < toDate &&
                    postQuery.Any(p => p.Id == c.PostId))
                .GroupBy(c => c.CommentDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalComments = g.Count()
                })
                .ToListAsync(cancellationToken);



            // Kết hợp dữ liệu và đảm bảo có đầy đủ tất cả các ngày
            var result = dateRange.Select(date =>
            {
                var postStat = dailyPostStats.FirstOrDefault(p => p.Date == date);
                var commentStat = dailyCommentStats.FirstOrDefault(c => c.Date == date);

               

                return new DailyStatViewModel
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    TotalPosts = postStat?.TotalPosts ?? 0,
                    TotalComments = commentStat?.TotalComments ?? 0,
                    TotalReach = postStat?.TotalReach ?? 0,
                    TotalReactions = postStat?.TotalReactions ?? 0,
                    PositiveMentions = postStat?.PositiveMentions ?? 0,
                    NegativeMentions = postStat?.NegativeMentions ?? 0,
                    SocialMentions = postStat?.SocialMentions ?? 0,
                    NonSocialMentions = (postStat?.TotalPosts ?? 0) - (postStat?.SocialMentions ?? 0),
                    UserGeneratedContent = postStat?.UserGeneratedContent ?? 0,
                    AVE = (postStat?.TotalReach ?? 0) * 0.07m,
                    AveragePresenceScore = (postStat?.TotalPosts ?? 0) > 0
                                ? (decimal)(postStat?.TotalReach ?? 0) / (postStat?.TotalPosts ?? 1)
                                : 0 

                };
            }).ToList();

            return result;
        }

        private bool IsSocialPlatform(Platform platform)
        {
            return platform == Platform.Facebook || platform == Platform.Tiktok
                    || platform == Platform.Youtube || platform == Platform.Website;
        }
    }
} 