using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Settings;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Settings
{
    public class ListSettingHandler : SettingBaseHandler, IRequestHandler<GetSettingsPaginationCommand, PaginationSet<SLMS.Entity.EntityModel.Settings>>
    {
        public ListSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<PaginationSet<SLMS.Entity.EntityModel.Settings>> Handle(GetSettingsPaginationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var settings = _unitOfWork.Setting.GetQueryable()
                .Where(x => x.IsActive == true);
            if (!string.IsNullOrEmpty(request.Type))
            {
                settings = settings.Where(x => x.Type.Contains(request.Type));
            }
            var query = settings.Select(x => new SLMS.Entity.EntityModel.Settings
            {
                Id = x.Id,
                Type = x.Type,
                Content = x.Content,
            }).OrderByDescending(x => x.CreatedDate);
            var result = await query.Pagination(request.PageIndex, request.PageSize);
            return result;
        }

    }
}
