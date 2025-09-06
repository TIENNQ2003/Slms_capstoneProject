using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;

using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel;
using Microsoft.AspNetCore.Http;

using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTrendingOverviewHandler : BaseHandler, IRequestHandler<GetTrendingOverviewQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTrendingOverviewHandler> _logger;

        public GetTrendingOverviewHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, ILogger<GetTrendingOverviewHandler> logger)
            : base(unitOfWork, httpContextAccessor)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTrendingOverviewQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();

            

                var topicQuery = _unitOfWork.Topic.GetQueryable()
                  .Where(t => t.IsActive && t.UserId.ToString() == userId);

                if (request.TopicId.HasValue)
                {
                    topicQuery = topicQuery.Where(t => t.Id == request.TopicId.Value);
                }

                var topicIds = topicQuery.Select(t => t.Id).ToList();

                var postQuery = _unitOfWork.Post.GetQueryable()
                .Where(p => p.IsActive && topicIds.Contains(p.TopicId));

                if (request.FromDate.HasValue)
                    postQuery = postQuery.Where(p => p.PublishDate >= request.FromDate);
                if (request.ToDate.HasValue)
                    postQuery = postQuery.Where(p => p.PublishDate <= request.ToDate);

                var posts = await postQuery.ToListAsync(cancellationToken);

                // Trending Hashtags (from content or title)
                var hashtagRegex = new Regex("#[\\w-]+", RegexOptions.Compiled);
                var hashtags = posts
                    .SelectMany(p => hashtagRegex.Matches((p.Title ?? "") + " " + (p.Content ?? "")).Select(m => m.Value.ToLower()))
                    .GroupBy(tag => tag)
                    .Select(g => new { Hashtag = g.Key, Count = g.Count() })
                    .OrderByDescending(h => h.Count)
                    .Take(10)
                    .ToList();

                // Trending Links (OriginUrl)
                var trendingLinks = posts
                    .Where(p => !string.IsNullOrEmpty(p.OriginUrl))
                    .GroupBy(p => p.OriginUrl.Trim())
                    .Select(g => new { Url = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToList();

                // Most Active Sites (from OriginUrl host)
                var trendingSites = posts
                    .Where(p => !string.IsNullOrEmpty(p.OriginUrl) && Uri.IsWellFormedUriString(p.OriginUrl, UriKind.Absolute))
                    .Select(p => new Uri(p.OriginUrl).Host.ToLower())
                    .GroupBy(host => host)
                    .Select(g => new { Host = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToList();

                return Success(new
                {
                    hashtags = hashtags.Select(h => new { hashtag = h.Hashtag, count = h.Count }),
                    links = trendingLinks.Select(l => new { url = l.Url, count = l.Count }),
                    sites = trendingSites.Select(s => new { host = s.Host, count = s.Count })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Trending overview error");
                return Error("Lỗi lấy dữ liệu xu hướng.");
            }
        }
    }
}
