using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Objects
{
    public class ListingObjectsHandler : ObjectBaseHandler, IRequestHandler<GetObjectsPaginationCommand, PaginationSet<ObjectViewModel>>
    {
        public ListingObjectsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, tiktokApiSettings, httpClient)
        {
        }

        public async Task<PaginationSet<ObjectViewModel>> Handle(GetObjectsPaginationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if(request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var objects = _unitOfWork.Object.GetQueryable();
            if (request.Platforms != null && request.Platforms.Any())
            {
                objects = objects.Where(x => request.Platforms.Contains((int)x.ObjectPlatform));
            }

            if (!string.IsNullOrWhiteSpace(request.Url))
            {
                objects = objects.Where(x => x.Url.Contains(request.Url));
            }
            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                objects = objects.Where(x => x.Name.Contains(request.SearchName));
            }
            var query = objects.Where(x => x.IsActive == true && x.UserId.ToString()==GetCurrentUserId())
            .Select(x => new ObjectViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Url = x.Url,
                ObjectPlatform = x.ObjectPlatform,
                Type = x.Type,
                CreatedDate = x.CreatedDate,
                IsActive = x.IsActive,
            }).OrderByDescending(x=>x.CreatedDate);
          
            var result = await query.Pagination(request.PageIndex, request.PageSize);
            //var result = await query.Pagination(request.PageIndex, request.PageSize, request.Sort);
            return result;
        }
    }
}
