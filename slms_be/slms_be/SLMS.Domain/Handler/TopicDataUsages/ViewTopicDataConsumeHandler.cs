using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.TopicDataUsages
{
    public class ViewTopicDataConsumeHandler : 
        TopicDataUsageBaseHandler, IRequestHandler<ViewTopicDataConsumeCommand, PaginationSet<TopicDataConsumeViewModel>> 
    {
        public ViewTopicDataConsumeHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<PaginationSet<TopicDataConsumeViewModel>> Handle(ViewTopicDataConsumeCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex <= 0 || request.PageSize <= 0)
            {
                return new PaginationSet<TopicDataConsumeViewModel>
                {
                    PageIndex = request.PageIndex,
                    Count = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                    Items = new List<TopicDataConsumeViewModel>()
                };
            }

            var currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }

            var query = _unitOfWork.Topic.GetQueryable(t => t.IsActive && t.CreatedBy.ToString() == currentUserId);

            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                query = query.Where(t => t.Name.Contains(request.SearchName));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var topics = await query
                .Include(t => t.TopicDataUsages.Where(td => td.IsActive))
                .OrderBy(t => t.Name)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var topicViewModels = topics.Select(t => new TopicDataConsumeViewModel
            {
                Id = t.Id,
                Name = t.Name,
                CreatedDate = t.CreatedDate,
                UsedDataInMb = t.TopicDataUsages?
                    .Where(td => td.IsActive)
                    .Sum(td => td.UsedDataInMb) ?? 0,
                LastUpdatedDate = t.TopicDataUsages?
                    .Where(td => td.IsActive)
                    .OrderByDescending(td => td.UpdatedDate)
                    .Select(td => td.UpdatedDate)
                    .FirstOrDefault()
            }).ToList();

            return new PaginationSet<TopicDataConsumeViewModel>
            {
                PageIndex = request.PageIndex,
                Count = topicViewModels.Count,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Items = topicViewModels
            };
        } 
    }

}