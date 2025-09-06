using MediatR;
using Microsoft.EntityFrameworkCore;
using SLMS.Data.Infrastructure.Interfaces;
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
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTopPostsByReactionHandler : BaseHandler, IRequestHandler<GetTopPostsByReactionQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTopPostsByReactionHandler> _logger;
        public GetTopPostsByReactionHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTopPostsByReactionHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTopPostsByReactionQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();

                DateTime fromDate = request.FromDate ?? DateTime.UtcNow.AddDays(-14);
                DateTime toDate = request.ToDate ?? DateTime.UtcNow;

                var query = _unitOfWork.Post.GetQueryable()
                           .Where(p => p.IsActive && p.Object != null
                           && p.Object.CreatedBy.ToString() == userId );

                if(request.FromDate.HasValue && request.ToDate.HasValue)
                {
                    query = query.Where(p => p.PublishDate >= request.FromDate.Value
                         && p.PublishDate <= request.ToDate.Value);
                }

                if (request.TopicId.HasValue)
                {
                    query = query.Where(p => p.TopicId == request.TopicId);
                }

                var result = await query
               .OrderByDescending(p => p.ReactionCount)
               .Take(request.Number)
               .Select(p => new TopPostByReaction
               {
                   Title = p.Title,
                   ObjectName = p.Object != null ? p.Object.Name : null,
                   PostPlatform = p.PostPlatform.ToString(),
                   ObjectType = p.Object != null ? p.Object.Type : null,
                   ReactionCount = p.ReactionCount ?? 0,
                   PublishDate = p.PublishDate,
                   CommentCount = p.CommentCount ?? 0,
                   OriginUrl = p.OriginUrl,
                   MediaCrisisType = p.MediaCrisisType,
                   MediaEffectType = p.MediaEffectType,
                   Content = p.Content,
                   SentimentType = p.SentimentType,
                   ReactionDetail = p.ReactionDetail,
                   ViewCount = p.ViewCount ?? 0
                   
               })
               .ToListAsync(cancellationToken);
                return Success(result, StatisticMessage.GET_STATISTIC_SUCCESS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception");
                return Error(StatisticMessage.STATISTIC_ERROR);
            }
        }
    }
} 