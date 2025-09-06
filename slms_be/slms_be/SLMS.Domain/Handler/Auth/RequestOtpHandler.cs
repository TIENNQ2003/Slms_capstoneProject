
using DocumentFormat.OpenXml.VariantTypes;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Domain.Command.Auth.SignUp;
using SLMS.Domain.Service.Interface.Report;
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
    public class RequestOtpHandler : AuthBaseHandler, IRequestHandler<RequestOtpCommand,ResponseViewModel>
    {
        private readonly IGmailSenderService _gmailSenderService;

        private readonly IWebHostEnvironment _env;

        public RequestOtpHandler(IUnitOfWork unitOfWork, IGmailSenderService gmailSenderService
                                   , IWebHostEnvironment env, IHttpContextAccessor httpContext,
                                    SLMS.Data.DBContext.SLMSDBContext context, IConfiguration config)
            : base(unitOfWork, httpContext, config, context)
        {
            _gmailSenderService = gmailSenderService;
            _env = env;
        }


        public async Task<ResponseViewModel> Handle(RequestOtpCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Hãy nhập email!",
                        
                    };
                }



                var existingUser = await _context.Users
                    .AnyAsync(u => u.Email == request.Email && u.DeletedDate == null);

                if (existingUser)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "422",
                        Message = "Email này đã tồn tại!",
                    };
                }

                var existingPhone = await _context.Users
                    .AnyAsync(u => u.Phone == request.Phone && u.DeletedDate == null);

               
                if (existingPhone)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "422",
                        Message = "Số điện thoại này đã tồn tại!",
                    };
                }

                var otp = new Random().Next(100000, 999999).ToString();

                //await _gmailSenderService.InitializeAsync(_env);

                await _gmailSenderService.SendEmailAsync(
                    request.Email,
                    "Gửi mã xác thực OTP",
                    $"Xin chào,\n\nMã OTP của bạn là: {otp}\nThời hạn hiệu lực: 2 phút.\n\nTrân trọng,\nSLMS System");

                // Xóa OTP cũ (nếu có)
                var existingOtp = await _context.UserOtpTemps.FirstOrDefaultAsync(x => x.Email == request.Email);
                if (existingOtp != null)
                {
                    _context.UserOtpTemps.Remove(existingOtp);
                }

                var imageUrl = request.ImageUrl ??
                    "https://res.cloudinary.com/dgfkrf2si/image/upload/v1753064645/slms_uploads/307ce493-b254-4b2d-8ba4-d12c080d6651_fxqapv.jpg";

                var otpEntry = new UserOtpTemps
                {
                    Email = request.Email,
                    OTP = otp,
                    FullName = request.FullName,
                    Password = request.Password,
                    Address = request.Address,
                    Phone = request.Phone,
                    ImageUrl = imageUrl,
                    CreatedDate = DateTime.Now,
                    Provider = request.Provider,
                    ExpiredAt = DateTime.Now.AddMinutes(2),
                    IsActive = true
                };

                _context.UserOtpTemps.Add(otpEntry);
                await _context.SaveChangesAsync();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "OTP đã gửi về gmail của bạn!",
                  
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                   
                };
            }
        }

    }
}
