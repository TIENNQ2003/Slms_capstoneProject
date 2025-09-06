using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.TopicDataUsages
{
    public class ViewUserDataConsumeHandler : TopicDataUsageBaseHandler, IRequestHandler<ViewUserDataConsumeCommand, PaginationSet<UserDataConsumeViewModel>>
    {
        public ViewUserDataConsumeHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<PaginationSet<UserDataConsumeViewModel>> Handle(ViewUserDataConsumeCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex <= 0 || request.PageSize <= 0)
            {
                return new PaginationSet<UserDataConsumeViewModel>
                {
                    PageIndex = request.PageIndex,
                    Count = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                    Items = new List<UserDataConsumeViewModel>()
                };
            }

            var query = _unitOfWork.User
                .GetQueryable()
                .Where(u => u.IsAdmin == false || u.IsAdmin == null);

            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                query = query.Where(u => u.FullName.Contains(request.SearchName));
            }


            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var users = await query
                .Include(u => u.Topics)
                .ThenInclude(t => t.TopicDataUsages.Where(td => td.IsActive))
                .OrderBy(u => u.FullName)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var userViewModels = users.Select(u => new UserDataConsumeViewModel
            {
                Id = u.Id,
                Name = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                TotalTopics = u.Topics?.Count(t => t.IsActive) ?? 0,
                UsedDataInMb = u.Topics?
                    .Where(t => t.IsActive)
                    .SelectMany(t => t.TopicDataUsages)
                    .Where(td => td.IsActive)
                    .Sum(td => td.UsedDataInMb) ?? 0
            }).ToList();

            return new PaginationSet<UserDataConsumeViewModel>
            {
                PageIndex = request.PageIndex,
                Count = userViewModels.Count,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Items = userViewModels
            };
        }
    }
}