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
    public class UpdateConsultationHandler : ConsultationBaseHandler, IRequestHandler<UpdateConsultationCommand, ResponseViewModel>
    {
        public UpdateConsultationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }

        public async Task<ResponseViewModel> Handle(UpdateConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultationToUpdate = await _unitOfWork.ConsultationForm.GetById(request.Id);
                if (consultationToUpdate == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy đối tượng đăng ký để cập nhật",
                        Data = request
                    };
                }

                _unitOfWork.ConsultationForm.Update(consultationToUpdate);

                var result = await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = result > 0 ? "200" : "400",
                    Message = result > 0 ? "Cập nhật thành công" : "Cập nhật thất bại",
                    Data = request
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
