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
using System.Runtime.Serialization;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTopObjectsByPostsHandler : BaseHandler, IRequestHandler<GetTopObjectsByPostsQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTopObjectsByPostsHandler> _logger;
        public GetTopObjectsByPostsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTopObjectsByPostsHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTopObjectsByPostsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = GetCurrentUserId();

                var result = await _unitOfWork.Object.GetQueryable()
                    .Where(o => o.IsActive && o.CreatedBy.ToString() == userId)
                    .Where(t => t.CreatedDate >= request.FromDate && t.CreatedDate <= request.ToDate)
                    .Select(o => new TopObjectByPosts
                    {
                        ObjectId = o.Id,
                        ObjectName = o.Name,
                        ObjectPlatform = o.ObjectPlatform.ToString(),
                        ObjectType = o.Type,
                        TotalPosts = o.Posts
                                  .Where(p => p.IsActive && (!request.TopicId.HasValue || p.TopicId == request.TopicId))
                                  .Count()
                    })
                    .OrderByDescending(x => x.TotalPosts)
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