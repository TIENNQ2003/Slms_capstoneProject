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
   public class ListConsultationHandler : ConsultationBaseHandler, IRequestHandler<GetListConsultationCommand, PaginationSet<ConsultationViewModel>>
    {

        public ListConsultationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }

        public async Task<PaginationSet<ConsultationViewModel>> Handle(GetListConsultationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0) 
            {
                request.PageIndex = 1;
            }

            if(request.PageSize == 0)
            {
                request.PageSize = 10;
            }

            var consultations = _unitOfWork.ConsultationForm.GetQueryable();

            var query = consultations
                        .Where(x => x.isSupported == false)
                        .Where(x => x.IsActive == true)
                        .Select(x => new ConsultationViewModel
                        {
                            Id = x.Id,
                            Email = x.Email,
                            FullName = x.FullName,
                            PhoneNumber = x.PhoneNumber,
                            CreatedDate = x.CreatedDate,
                            Position = x.Position,
                            Company = x.Company,
                            DetailDemand = x.DetailDemand,

                        })
                       
                        .OrderByDescending(x => x.CreatedDate);

            var result = await query.Pagination(request.PageIndex, request.PageSize);

            return result;
        }

    }
}
