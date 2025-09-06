using MediatR;
using Microsoft.AspNetCore.Http;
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
    public class CreateSupportFormHandler : ConsultationBaseHandler, IRequestHandler<CreateSupportFormCommand, ResponseViewModel>
    {
        public CreateSupportFormHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {


        }

        public async Task<ResponseViewModel> Handle(CreateSupportFormCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultation = new ConsultationForms
                {
                    //FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    DetailDemand = request.DetailDemand,
                    CreatedDate = DateTime.UtcNow,
                    isSupported = true,

                };

                _unitOfWork.ConsultationForm.Insert(consultation);

                var result = await _unitOfWork.CommitAsync();

                var responseViewModel = new ResponseViewModel();

                if (result > 0)
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Đăng ký báo cáo hỗ trợ thành công",
                        Data = consultation
                    };
                    return responseViewModel;
                }

                responseViewModel = new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Đăng ký hỗ trợ thất bại",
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
