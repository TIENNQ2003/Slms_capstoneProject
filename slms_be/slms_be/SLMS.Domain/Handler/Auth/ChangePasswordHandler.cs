using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Domain.Command.Auth.ForgotPassword;
using SLMS.Domain.Service.Interface.User;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
    public class ChangePasswordHandler :  AuthBaseHandler, IRequestHandler<ChangePasswordCommand, ResponseViewModel>
    {
        private readonly ICurrentUserService _currentUserService;


        public ChangePasswordHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config,
            SLMS.Data.DBContext.SLMSDBContext context, ICurrentUserService currentUserService)
            : base(unitOfWork, httpContext, config, context)
        {
            _currentUserService = currentUserService;
        }

        public async Task<ResponseViewModel> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Vui lòng nhập mật khẩu hiện tại và mật khẩu mới",
                        Data = null
                    };
                }

                if (request.CurrentPassword == request.NewPassword)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Mật khẩu mới phải khác mật khẩu cũ",
                        Data = null
                    };
                }

                var userId = _currentUserService.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "401",
                        Message = "Unauthorized",
                        Data = null
                    };
                }

                //var user = await _context.Users
                //         .FirstOrDefaultAsync(u => u.Id.ToString() == userId && u.DeletedDate == null);

                var user = await _unitOfWork.User
                               .GetQueryable().FirstOrDefaultAsync(u => u.Id.ToString() == userId && u.DeletedDate == null);

                if (user == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy người dùng",
                        Data = null
                    };
                }

                if (userId != user.Id.ToString())
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "401",
                        Message = "Unauthorized",
                        Data = null
                    };
                }

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.Password);
                if (!isPasswordValid)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Bạn đã nhập không đúng mật khẩu cũ",
                        Data = null
                    };
                }



                user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

                await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Đổi mật khẩu thành công!",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                    Data = null
                };
            }
        }



    }
}
