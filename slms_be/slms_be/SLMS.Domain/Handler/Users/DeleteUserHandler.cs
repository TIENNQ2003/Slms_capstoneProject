using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
    public class DeleteUserHandler : UserBaseHandler, IRequestHandler<DeleteUserCommand, ResponseViewModel>
    {
        public DeleteUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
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
                var UserToDelete = await _unitOfWork.User.GetById(request.Id);
                if (UserToDelete != null)
                {
                    //update User
                    UserToDelete.IsActive = false;
                    _unitOfWork.User.Update(UserToDelete);
                }
                var topicUsers = _unitOfWork.Topic.GetQueryable(to => to.UserId == request.Id && to.IsActive).ToList();
                foreach (var obj in topicUsers)
                {
                    obj.IsActive = false;
                }
                _unitOfWork.Topic.Update(topicUsers);

                //var walletUsers = await _unitOfWork.Wallet.GetQueryable().FirstOrDefaultAsync(x=>x.UserId==request.Id);
                //walletUsers.IsActive = false;
                //_unitOfWork.Wallet.Update(walletUsers);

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
