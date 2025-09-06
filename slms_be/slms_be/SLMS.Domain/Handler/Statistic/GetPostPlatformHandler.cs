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
using Microsoft.Extensions.Logging;
using SLMS.Domain.Helper.Constant;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetPostPlatformHandler : BaseHandler, IRequestHandler<GetPostPlatformQuery, ResponseViewModel>
    {
        private readonly ILogger<GetPostPlatformHandler> _logger;
        public GetPostPlatformHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetPostPlatformHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetPostPlatformQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate > request.ToDate) {
                    return BadRequest();
                }
                var userId = GetCurrentUserId();

                var topicQuery = _unitOfWork.Topic.GetQueryable()
                            .Where(t => t.IsActive && t.UserId.ToString() == userId);

                            
                var topicIds = await topicQuery.Select(t => t.Id).ToListAsync(cancellationToken);

                var postQuery = _unitOfWork.Post.GetQueryable().Where(p => p.IsActive );

                if (request.TopicId.HasValue)
                {
                    postQuery = postQuery.Where(p => request.TopicId == p.TopicId);
                }

                if (request.FromDate.HasValue)
                {
                    postQuery = postQuery.Where(p => p.PublishDate >= request.FromDate.Value);
                }
                if (request.ToDate.HasValue)
                {
                    postQuery = postQuery.Where(p => p.PublishDate <= request.ToDate.Value);
                }
                var result = await postQuery
                    .GroupBy(p => p.PostPlatform)
                    .Select(g => new PostPlatform { Platform = g.Key.ToString(), TotalPosts = g.Count() })
                    .OrderByDescending(x => x.TotalPosts)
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