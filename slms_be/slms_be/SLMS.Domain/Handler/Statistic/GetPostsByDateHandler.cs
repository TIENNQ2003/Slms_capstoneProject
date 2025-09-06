using MediatR;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Service.Interface.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.ViewModel;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Handler;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.Extensions.Logging;
using SLMS.Domain.Helper.Constant;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetPostsByDateHandler : BaseHandler, IRequestHandler<GetPostsByDateQuery, ResponseViewModel>
    {
        private readonly ILogger<GetPostsByDateHandler> _logger;
        public GetPostsByDateHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetPostsByDateHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetPostsByDateQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate > request.ToDate)
                {
                    return BadRequest("From date cannot be greater than To date.");
                }

                var userId = GetCurrentUserId();

                var topicIdsQuery = await _unitOfWork.Topic.GetQueryable()
                        .Where(t => t.IsActive && t.UserId.ToString() == userId)
                        .Select(t => t.Id)
                        .ToListAsync(cancellationToken);

                var postQuery = _unitOfWork.Post.GetQueryable().Where(p => p.IsActive);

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


                var posts = await postQuery.ToListAsync(cancellationToken);

                var allPlatforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };

                var datesWithPlatforms = posts
                    .GroupBy(p => p.PublishDate.Value.Date)
                    .Select(g => {
                        var platforms = allPlatforms.Select(pf => {
                            var count = g.Count(p => p.PostPlatform.ToString() == pf);
                            return new PlatformPostCount { Platform = pf, PostCount = count };
                        }).ToList();
                        return new DateWithPlatforms {
                            Date = g.Key,
                            TotalPosts = g.Count(),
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