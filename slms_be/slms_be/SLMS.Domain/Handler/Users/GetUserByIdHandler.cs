using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Users;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using static SLMS.Domain.ViewModel.Objects.SecurityObjectId.TikTokUserInfoResponse.UserInfo;

namespace SLMS.Domain.Handler.Users
{
    public class GetUserByIdHandler : UserBaseHandler, IRequestHandler<GetUserByUserIdCommand, ResponseViewModel>
    {
        public GetUserByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(GetUserByUserIdCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var checkUser = await CheckUserExistByID(request.Id);
                if (!checkUser)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Đối tượng không tồn tại",
                        Data = request
                    };
                }
                var entity = await _unitOfWork.User.GetById(request.Id);

                //var walletUsers = await _unitOfWork.Wallet.GetQueryable().FirstOrDefaultAsync(x => x.UserId == request.Id);
                var result = new UserViewModel
                {
                    Id = request.Id,
                    Email = entity.Email,
                    Phone = entity.Phone,
                    FullName = entity.FullName,
                    Address = entity.Address,
                    IsActive = entity.IsActive,
                    MaxCrawlTime = entity.MaxCrawlTime,
                    CreatedDate = entity.CreatedDate,
                    // Balance= walletUsers.Balance
                };
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Lấy dữ liệu thành công",
                    Data = result
                }; ;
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
