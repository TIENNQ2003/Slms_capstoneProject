using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ConsultationForm
{
    public class CreateConsultationHandler : BaseHandler, IRequestHandler<CreateConsultationCommand, ResponseViewModel>
    {
        public CreateConsultationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<ResponseViewModel> Handle(CreateConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultation = new ConsultationForms
                {
                    FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    DetailDemand = request.DetailDemand,
                    CreatedDate = DateTime.UtcNow,
                    Position = request.Position,
                    Company = request.Company
                };

                _unitOfWork.ConsultationForm.Insert(consultation);

                var result = await _unitOfWork.CommitAsync();

                var responseViewModel = new ResponseViewModel();

                if (result > 0)
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Đăng ký tư vấn thành công",
                        Data = consultation
                    };
                    return responseViewModel;
                }

                responseViewModel =  new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Đăng ký tư vấn thất bại",
                    Data = null
                };

                return responseViewModel;
            }
            catch (Exception ex)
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
