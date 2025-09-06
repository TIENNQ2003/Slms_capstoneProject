using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.Handler;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.Extensions.Logging;
using SLMS.Domain.Helper.Constant;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetPostInteractionsByDateHandler : BaseHandler, IRequestHandler<GetPostInteractionsByDateQuery, ResponseViewModel>
    {
        private readonly ILogger<GetPostInteractionsByDateHandler> _logger;
        public GetPostInteractionsByDateHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetPostInteractionsByDateHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetPostInteractionsByDateQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate > request.ToDate)
                {
                    return BadRequest();
                }
                var userId = GetCurrentUserId();

                var topicIds = _unitOfWork.Topic.GetQueryable().Where(t =>
                          t.UserId.ToString() == userId)
                         .Select(t => t.Id);


                var postsQuery = _unitOfWork.Post.GetQueryable()
                        .Where(p => p.IsActive
                            && p.PublishDate != null
                            && p.PublishDate.Value.Date >= request.FromDate
                            && p.PublishDate.Value.Date <= request.ToDate);

             

                if (request.TopicId.HasValue)
                {
                    postsQuery = postsQuery.Where(p => topicIds.Contains(p.TopicId));
                }

                var posts = await postsQuery.ToListAsync(cancellationToken);

                var allPlatforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };
                var datesWithPlatforms = posts
                    .GroupBy(p => p.PublishDate.Value.Date)
                    .Select(g => {
                        var platforms = allPlatforms.Select(pf => {
                            var platPosts = g.Where(p => p.PostPlatform.ToString() == pf);
                            return new PlatformInteractionCount {
                                Platform = pf,
                                TotalReactions = platPosts.Sum(p => p.ReactionCount ?? 0),
                                TotalComments = platPosts.Sum(p => p.CommentCount ?? 0),
                                TotalReshares = platPosts.Sum(p => p.ReshareCount ?? 0)
                            };
                        }).ToList();
                        return new DateInteractionWithPlatforms {
                            Date = g.Key,
                            TotalReactions = g.Sum(p => p.ReactionCount ?? 0),
                            TotalComments = g.Sum(p => p.CommentCount ?? 0),
                            TotalReshares = g.Sum(p => p.ReshareCount ?? 0),
                            Platforms = platforms
                        };
                    }).OrderBy(x => x.Date).ToList();
                return Success(datesWithPlatforms, StatisticMessage.GET_STATISTIC_SUCCESS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception");
                return Error(StatisticMessage.STATISTIC_ERROR);
            }
        }
    }
} 