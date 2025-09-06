using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.ViewModel;
using SLMS.Domain.Handler;
using Microsoft.AspNetCore.Http;
using System;
using SLMS.Domain.Helper.Constant;
using Microsoft.Extensions.Logging;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetCommentSentimentHandler : BaseHandler, IRequestHandler<GetCommentSentimentQuery, ResponseViewModel>
    {
        private readonly ILogger<GetCommentSentimentHandler> _logger;
        public GetCommentSentimentHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetCommentSentimentHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetCommentSentimentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();

                var topicQuery = _unitOfWork.Topic.GetQueryable()
                   .Where(t => t.IsActive && t.CreatedBy.ToString() == userId);

                if (request.TopicId.HasValue)
                {
                    var topicGuid = request.TopicId;
                    topicQuery = topicQuery.Where(t => t.Id == topicGuid);
                }

                var topicIds = await topicQuery.Select(t => t.Id).ToListAsync(cancellationToken);

                var postQuery = _unitOfWork.Post.GetQueryable().Where(p => p.IsActive && topicIds.Contains(p.TopicId));
                if (request.FromDate.HasValue)
                {
                    postQuery = postQuery.Where(p => p.PublishDate >= request.FromDate.Value);
                }
                if (request.ToDate.HasValue)
                {
                    postQuery = postQuery.Where(p => p.PublishDate <= request.ToDate.Value);
                }
                var postIds = postQuery.Select(p => p.Id);

                var comments = await _unitOfWork.Comment.GetQueryable()
                    .Where(c => c.IsActive && postIds.Contains(c.PostId))
                    .Include(c => c.Post)
                    .ToListAsync(cancellationToken);
                var allPlatforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };

                var sentimentsWithPlatforms = comments
                    .GroupBy(c => c.CommentSentimentType)
                    .Select(g => {
                        var platforms = allPlatforms.Select(pf => {
                            var count = g.Count(c => c.Post.PostPlatform.ToString() == pf);
                            return new PlatformCommentCount { Platform = pf, TotalComments = count };
                        }).ToList();
                        return new SentimentWithPlatforms {
                            CommentSentimentType = g.Key.ToString(),
                            TotalComments = g.Count(),
                            Platforms = platforms
                        };
                    }).OrderByDescending(x => x.TotalComments).ToList();
                return Success(sentimentsWithPlatforms, StatisticMessage.GET_STATISTIC_SUCCESS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception");
                return Error(StatisticMessage.STATISTIC_ERROR);
            }
        }
    }
} 