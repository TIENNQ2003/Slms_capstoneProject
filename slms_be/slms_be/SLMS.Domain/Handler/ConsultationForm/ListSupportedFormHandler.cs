using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Consultations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ConsultationForm
{
    public class ListSupportedFormHandler : ConsultationBaseHandler, IRequestHandler<GetListSupportedFormCommand, PaginationSet<SupportedFormViewModel>>
    {
        public ListSupportedFormHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<PaginationSet<SupportedFormViewModel>> Handle(GetListSupportedFormCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }

            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }

            var consultations = _unitOfWork.ConsultationForm.GetQueryable();

            var query = consultations
                        .Where(x => x.isSupported == true)
                        .Where(x => x.IsActive == true)
                          .OrderByDescending(x => x.CreatedDate)
                        .Select(x => new SupportedFormViewModel
                        {
                            Id = x.Id,
                            Email = x.Email ?? string.Empty,
                            DetailDemand = x.DetailDemand ?? string.Empty,
                            CreatedDate = x.CreatedDate,
                            Status = x.Status ?? 0
                            

                        });

                       

            var result = await query.Pagination(request.PageIndex, request.PageSize);

            return result;
        }

    }
}
