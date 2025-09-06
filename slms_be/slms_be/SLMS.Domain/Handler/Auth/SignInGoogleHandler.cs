using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
    public class SignInGoogleHandler : AuthBaseHandler, IRequestHandler<SignInWithGoogleCommand, ResponseViewModel>
    {
        private readonly HttpClient _httpClient;

        public SignInGoogleHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config,
           SLMS.Data.DBContext.SLMSDBContext context, HttpClient httpClient)
           : base(unitOfWork, httpContext, config, context)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseViewModel> Handle(SignInWithGoogleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.AccessToken))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "AccessToken là bắt buộc",
                        Data = null
                    };
                }

                var googleUser = await GetGoogleUserInfo(request.AccessToken);

                if (googleUser == null || string.IsNullOrWhiteSpace(googleUser.Email))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Google token không hợp lệ hoặc không thể lấy thông tin email!",
                        Data = null
                    };
                }

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == googleUser.Email && u.DeletedDate == null);

                if (user == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Tài khoản chưa được đăng ký. Vui lòng đăng ký trước!",
                        Data = null
                    };
                }

                var token = GenerateJwtToken(user);

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Đăng nhập thành công",
                    Data = new LoginResponse
                    {
                        Id = user.Id,
                        Email = user.Email,
                        AccessToken = token
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Lỗi máy chủ: " + ex.Message,
                    Data = null
                };
            }
        }


 
    }
}
