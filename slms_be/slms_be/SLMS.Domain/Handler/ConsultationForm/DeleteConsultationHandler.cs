using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ConsultationForm
{
    public class DeleteConsultationHandler : ConsultationBaseHandler, IRequestHandler<DeleteConsultationCommand, ResponseViewModel>
    {
        public DeleteConsultationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }


        public async Task<ResponseViewModel> Handle(DeleteConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultation = await _unitOfWork.ConsultationForm.GetById(request.Id);

                if (consultation == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Đối tượng không tồn tại",
                        Data = request
                    };
                }

                consultation.IsActive = false;

                //_unitOfWork.ConsultationForm.Delete(consultation.Id);

                var result = await _unitOfWork.CommitAsync();

                var response = new ResponseViewModel();

                if (result > 0)
                {
                    response = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Xóa thành công",
                        Data = request
                    };
                }
                else
                {
                    response = new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Xóa thất bại",
                        Data = request
                    };
                }

                return response;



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
