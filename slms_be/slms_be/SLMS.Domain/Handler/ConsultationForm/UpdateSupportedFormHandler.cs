using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
    public class UpdateSupportedFormHandler : ConsultationBaseHandler,  IRequestHandler<UpdateSupportedFormWithIdCommand, ResponseViewModel>
    {
        public UpdateSupportedFormHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) { }

        public async Task<ResponseViewModel> Handle(UpdateSupportedFormWithIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var consultationToUpdate = await _unitOfWork.ConsultationForm
      .GetQueryable()
      .Where(x => x.Id == request.Id && x.isSupported == true
         )
      .Select(x => new ConsultationForms
      {
          Id = x.Id,
          DetailDemand = x.DetailDemand,
          isSupported = x.isSupported,
          Email = x.Email,
          PhoneNumber = x.PhoneNumber,
          CreatedBy = x.CreatedBy == null ? Guid.Empty : x.CreatedBy,
          CreatedDate = x.CreatedDate == null ? DateTime.Now : x.CreatedDate,
          IsActive = x.IsActive,
          // Nếu cần thêm property khác thì add vào
      })
      .FirstOrDefaultAsync(cancellationToken);

                if (consultationToUpdate == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy đối tượng đăng ký để cập nhật",
                        Data = request
                    };
                }
               
                consultationToUpdate.Status = request.Status;
                _unitOfWork.ConsultationForm.Update(consultationToUpdate);

                var result = await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = result > 0 ? "200" : "400",
                    Message = result > 0 ? "Cập nhật thành công" : "Cập nhật thất bại",
                    Data = request
                };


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
