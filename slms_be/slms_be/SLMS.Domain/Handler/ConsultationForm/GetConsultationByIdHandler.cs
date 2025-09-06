using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.ConsultationForm;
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
   public class GetConsultationByIdHandler : ConsultationBaseHandler, IRequestHandler<GetConsultationByIdCommand, ResponseViewModel>
    {
        public GetConsultationByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }

        public async Task<ResponseViewModel> Handle(GetConsultationByIdCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var entity = await _unitOfWork.ConsultationForm.GetById(request.Id);

                var result = new ConsultationViewModel
                {
                    Id = entity.Id,
                    Email = entity.Email,
                    FullName = entity.FullName,
                    PhoneNumber = entity.PhoneNumber,
                    CreatedDate = entity.CreatedDate,
                    Position = entity.Position,
                    Company = entity.Company,
                    DetailDemand = entity.DetailDemand,
                };

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Data = result
                };
            }
            catch(Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                    Data = request
                };
            }
            

        }


    }
}
