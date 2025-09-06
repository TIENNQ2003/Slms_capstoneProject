using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using SLMS.Domain.ViewModel.Topic;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Http;

namespace SLMS.Domain.Handler.Topic
{
    public class ListingTopicsHandler : TopicBaseHandler, IRequestHandler<GetTopicsPaginationCommand, PaginationSet<TopicViewModel>>
    {
        public ListingTopicsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<PaginationSet<TopicViewModel>> Handle(GetTopicsPaginationCommand request, CancellationToken cancellationToken) {
            try {
                var currentUserId = GetCurrentUserId();
                var query = _unitOfWork.Topic.GetQueryable(t => t.IsActive && t.CreatedBy.ToString() == currentUserId);

                if (!string.IsNullOrWhiteSpace(request.SearchName)) {
                    query = query.Where(t => t.Name.Contains(request.SearchName));
                }

                var totalCount = await query.CountAsync(cancellationToken);
                var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

                var topics = await query
                    .Include(t => t.TopicObjects)
                    .ThenInclude(to => to.Object)
                    .Include(t => t.TopicKeyWords.Where(tk => tk.IsActive))
                    .Include(t => t.TopicSettings.Where(ts => ts.IsActive))
                    .OrderByDescending(t => t.UpdatedDate)
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var topicViewModels = topics.Select(t => new TopicViewModel {
                    Id = t.Id,
                    Name = t.Name,
                    CreatedDate = t.CreatedDate,
                    LastCrawlDate = t.LastCrawlDate,
                    UpdatedDate = t.UpdatedDate,
                    SearchType = t.SearchType,
                    CrawlDateFrom = t.CrawlDateFrom,
                    ObjectIds = t.TopicObjects.Where(to => to.IsActive).Select(to => to.ObjectId).ToList(),
                    Objects = t.TopicObjects.Where(to => to.IsActive).Select(to => new ObjectShortViewModel {
                        Id = to.ObjectId,
                        Name = to.Object != null ? to.Object.Name : string.Empty,
                        ObjectPlatform = to.Object != null ? (int)to.Object.ObjectPlatform : -1
                    }).ToList(),
                    KeywordsList = t.TopicKeyWords.Select(tk => new TopicKeywordResponseViewModel { Id = tk.Id, Keyword = tk.Keywords }).ToList(),
                    SettingsList = t.TopicSettings.Select(ts => new TopicSettingViewModel { Id = ts.Id, CrawlTime = ts.CrawlTime }).ToList(),
                    Status = t.Status,
                    IsAutoCrawler = t.IsAutoCrawler,
                }).ToList();

                return new PaginationSet<TopicViewModel> {
                    PageIndex = request.PageIndex,
                    Count = request.PageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    Items = topicViewModels
                };
            }
            catch (Exception ex) {
                return new PaginationSet<TopicViewModel> {
                    PageIndex = request.PageIndex,
                    Count = request.PageSize,
                    TotalCount = 0,
                    TotalPages = 0,
                    Items = null
                };
            }
        }
    }
} 