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
using Training.Data.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using SLMS.Domain.Helper.Constant;
using Microsoft.Extensions.Logging;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTopCommentedPostsHandler : BaseHandler, IRequestHandler<GetTopCommentedPostsQuery, ResponseViewModel> {
        private readonly ILogger<GetTopCommentedPostsHandler> _logger;
        public GetTopCommentedPostsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTopCommentedPostsHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTopCommentedPostsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();
                var topicIds = _unitOfWork.Topic.GetQueryable().Where(t => t.IsActive && t.CreatedBy.ToString() == userId).Select(t => t.Id);
                var result = await _unitOfWork.Post.GetQueryable()
                    .Where(p => p.IsActive && topicIds.Contains(p.TopicId))
                    .OrderByDescending(p => p.CommentCount)
                    .Take(5)
                    .Select(p => new TopCommentedPost { Title = p.Title, CommentCount = p.CommentCount ?? 0 })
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