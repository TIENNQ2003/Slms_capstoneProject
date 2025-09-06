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
    public class GetTopTopicsByInteractionHandler : BaseHandler, IRequestHandler<GetTopTopicsByInteractionQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTopTopicsByInteractionHandler> _logger;
        public GetTopTopicsByInteractionHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTopTopicsByInteractionHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTopTopicsByInteractionQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();

                var result = await _unitOfWork.Topic.GetQueryable()
                    .Where(t => t.IsActive && t.UserId.ToString() == userId)
                    .Where(t => (!request.TopicId.HasValue || t.Id == request.TopicId))
                    .Where(t => t.CreatedDate >= request.FromDate && t.CreatedDate <= request.ToDate)
                    .Select(t => new TopTopicByInteraction
                    {
                        TopicName = t.Name,
                        ReactionCount = t.Posts.Where(p => p.IsActive).Sum(p => p.ReactionCount ?? 0),
                        CommentCount = t.Posts.Where(p => p.IsActive).Sum(p => p.CommentCount ?? 0),
                        ReshareCount = t.Posts.Where(p => p.IsActive).Sum(p => p.ReshareCount ?? 0),
                        TotalInteraction = t.Posts.Where(p => p.IsActive).Sum(p => (p.ReactionCount ?? 0) + (p.CommentCount ?? 0) + (p.ReshareCount ?? 0))
                    })
                    .OrderByDescending(x => x.TotalInteraction)
                    .Take(request.Number)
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