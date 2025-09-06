using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
    public class DeleteSupportedFormHandler : ConsultationBaseHandler, IRequestHandler<DeleteSupportedFormCommand, ResponseViewModel>
    {
        public DeleteSupportedFormHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }

        public async Task<ResponseViewModel> Handle(DeleteSupportedFormCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultation = await _unitOfWork.ConsultationForm
                    .GetQueryable()
                     .Where(x => x.Id == request.Id && x.isSupported == true)
                    .FirstOrDefaultAsync(cancellationToken);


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
