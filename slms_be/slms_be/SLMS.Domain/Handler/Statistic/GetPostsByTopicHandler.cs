using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.Handler;
using SLMS.Domain.ViewModel;
using Microsoft.AspNetCore.Http;
using System;
using SLMS.Domain.Helper.Constant;
using Microsoft.Extensions.Logging;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetPostsByTopicHandler : BaseHandler, IRequestHandler<GetPostsByTopicQuery, ResponseViewModel>
    {
        private readonly ILogger<GetPostsByTopicHandler> _logger;
        public GetPostsByTopicHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetPostsByTopicHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetPostsByTopicQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate > request.ToDate) {
                    return BadRequest();
                }

                var userId = GetCurrentUserId();

                var topicQuery = _unitOfWork.Topic.GetQueryable()
                     .Where(t => t.IsActive && t.UserId.ToString() == userId);

            
                var topics = await topicQuery.ToListAsync(cancellationToken);

                var postsQuery = _unitOfWork.Post.GetQueryable()
                    .Where(p => p.IsActive);

                if (request.FromDate.HasValue)
                {
                    postsQuery = postsQuery.Where(p => p.PublishDate >= request.FromDate.Value);
                }

                if (request.ToDate.HasValue)
                {
                    postsQuery = postsQuery.Where(p => p.PublishDate <= request.ToDate.Value);
                }

                var topicIds = topics.Select(t => t.Id).ToList();

                postsQuery = postsQuery.Where(p => topicIds.Contains(p.TopicId));

                var posts = await postsQuery.ToListAsync(cancellationToken);

                var allPlatforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };

                var topicsWithPlatforms = topics.Select(t => {
                    var topicPosts = posts.Where(p => p.TopicId == t.Id).ToList();

                    var platforms = allPlatforms.Select(pf => {
                        var count = topicPosts.Count(p => p.PostPlatform.ToString() == pf);
                        return new PlatformPostCount { Platform = pf, PostCount = count };
                    }).ToList();

                    return new TopicWithPlatforms {
                        TopicName = t.Name,
                        TotalPostCount = topicPosts.Count,
                        Platforms = platforms
                    };
                }).OrderByDescending(x => x.TotalPostCount)
                .ToList();

                return Success(topicsWithPlatforms, StatisticMessage.GET_STATISTIC_SUCCESS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception");
                return Error(StatisticMessage.STATISTIC_ERROR);
            }
        }
    }
} 