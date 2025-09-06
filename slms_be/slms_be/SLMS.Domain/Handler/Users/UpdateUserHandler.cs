using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Users;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Users
{
    public class UpdateUserHandler : UserBaseHandler, IRequestHandler<UpdateUserCommand, ResponseViewModel>
    {
        public UpdateUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkUser = await CheckUserExistByID(request.Id);
                if (!checkUser)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Người dùng không tồn tại",
                        Data = request
                    };
                }
                var UserToUpdate = await _unitOfWork.User.GetById(request.Id);
                UserToUpdate.Email = request.Email;
                //UserToUpdate.Password = request.Password;
                UserToUpdate.Phone = request.Phone;
                UserToUpdate.FullName = request.FullName;
                UserToUpdate.Address = request.Address;
                //UserToUpdate.MaxCrawlTime = request.MaxCrawlTime;
                //UserToUpdate.IsAdmin = false;
                //UserToUpdate.IsActive = request.IsActive;
                

                _unitOfWork.User.Update(UserToUpdate);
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
                // Gợi ý log lỗi tại đây nếu có ILogger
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
