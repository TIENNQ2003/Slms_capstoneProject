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
using SLMS.Entity.EntityModel;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetPostSentimentByDateHandler : BaseHandler, IRequestHandler<GetPostSentimentByDateQuery, ResponseViewModel>
    {
        private readonly ILogger<GetPostSentimentByDateHandler> _logger;

        public GetPostSentimentByDateHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetPostSentimentByDateHandler> logger)
            : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetPostSentimentByDateQuery request, CancellationToken cancellationToken)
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


                var topicIds = await topicQuery.Select(t => t.Id).ToListAsync(cancellationToken);

                var postQuery = _unitOfWork.Post.GetQueryable()
                    .Where(p => p.IsActive && topicIds.Contains(p.TopicId) && p.PublishDate.HasValue);

                DateTime toDate = request.ToDate ?? DateTime.UtcNow.Date;
                DateTime fromDate = request.FromDate ?? toDate.AddDays(-14);

                postQuery = postQuery.Where(p => p.PublishDate >= fromDate && p.PublishDate <= toDate);

                var groupedData = await postQuery
                                 .GroupBy(p => new { Date = p.PublishDate.Value.Date, p.SentimentType })
                                 .Select(g => new
                                 {
                                     g.Key.Date,
                                     g.Key.SentimentType,
                                     TotalPosts = g.Count()
                                 })
                                 .ToListAsync(cancellationToken);

                // Tính tổng post theo ngày
                var totalByDate = groupedData
                    .GroupBy(x => x.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalPostByDate = g.Sum(x => x.TotalPosts),
                        Sentiments = g.Select(x => new
                        {
                            SentimentType = x.SentimentType,
                            TotalPosts = x.TotalPosts
                        }).ToList()
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                // Tổng tất cả post trong khoảng thời gian
                int grandTotalPosts = groupedData.Sum(x => x.TotalPosts);

                var result = totalByDate.Select(x => new PostSentimentByDateDetailViewModel
                {
                    Date = x.Date,
                    TotalPostByDate = x.TotalPostByDate,
                    Sentiments = x.Sentiments.Select(s => new SentimentCountViewModel
                    {
                        SentimentType = (Sentiment)s.SentimentType,
                        TotalPosts = s.TotalPosts
                    }).ToList()
                }).ToList();

                var finalResponse = new PostSentimentByDateResponseViewModel
                {
                   
                    GrandTotalPosts = grandTotalPosts,
                    Data = result
                };

                return Success(finalResponse, StatisticMessage.GET_STATISTIC_SUCCESS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception in GetPostSentimentByDateHandler");
                return Error(StatisticMessage.STATISTIC_ERROR);
            }
        }
    }
}