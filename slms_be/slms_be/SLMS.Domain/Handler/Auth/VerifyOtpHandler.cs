using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Data.DBContext;
using SLMS.Domain.Command.Auth.SignUp;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
   public class VerifyOtpHandler : AuthBaseHandler, IRequestHandler<VerifyOtpCommand, ResponseViewModel>
    {

        public VerifyOtpHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext,
                                   IConfiguration config, SLMS.Data.DBContext.SLMSDBContext context)
                             : base(unitOfWork, httpContext, config, context)
                            {
                            }

        public async Task<ResponseViewModel> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var cached = await _context.UserOtpTemps
                    .FirstOrDefaultAsync(x => x.Email == request.Email);

                if (cached == null || cached.ExpiredAt < DateTime.UtcNow)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "OTP đã hết hạn hoặc không khả dụng!",
                        
                    };
                }

                if (!string.Equals(cached.OTP?.Trim(), request.OTP?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "OTP không đúng!",
                       
                    };
                }

                var newUser = new SLMS.Entity.EntityModel.Users
                {
                    Email = request.Email,
                    FullName = cached.FullName,
                    Password = cached.Password ?? "",
                    Address = cached.Address,
                    Phone = cached.Phone,
                    ImageUrl = cached.ImageUrl,
                    Provider = cached.Provider,
                    IsActive = true,
                    IsFreeTrial = true,
                    MaxCrawlTime = 3,
                    CreatedDate = DateTime.UtcNow,
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                //var newWallet = new Wallets
                //{
                //    UserId = newUser.Id,
                //    Balance = 0,
                //    CreatedDate = DateTime.Now,
                //    UpdatedDate = DateTime.Now,
                //    IsActive = true
                //};

                //_context.Wallets.Add(newWallet);

                // Xoá OTP sau khi dùng
                _context.UserOtpTemps.Remove(cached);

                await _context.SaveChangesAsync();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Đăng ký thành công!",
                   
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
