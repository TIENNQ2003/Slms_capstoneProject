using MediatR;
using Microsoft.AspNetCore.Http;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
   public class SignInHandler : AuthBaseHandler, IRequestHandler<SignInCommand, ResponseViewModel>
    {

        public SignInHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config, SLMS.Data.DBContext.SLMSDBContext context)
            : base(unitOfWork, httpContext, config, context)
        {
        }
        public async Task<ResponseViewModel> Handle(SignInCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Email và mật khẩu là bắt buộc",
                        Data = null
                    };
                }


                //var user = await _context.Users
                //    .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedDate == null);

                var user = await _unitOfWork.User.GetQueryable()
                         .FirstOrDefaultAsync(u => u.IsActive && u.Email == request.Email && u.DeletedDate == null);


                if (user == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Email không tồn tại. Vui lòng kiểm tra lại",
                        Data = null
                    };
                }




                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
                if (!isPasswordValid)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Sai mật khẩu!",
                        Data = null
                    };
                }

                var token = GenerateJwtToken(user);

                var loginResponse = new LoginResponse
                {
                    AccessToken = token,
                    Email = user.Email,
                    Id = user.Id,
                    IsAdmin = user.IsAdmin.HasValue && user.IsAdmin.Value ? 1 : 0,
                    role = user.IsAdmin == true ? "Admin" : "User"
                };

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Đăng nhập thành công",
                    Data = loginResponse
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
