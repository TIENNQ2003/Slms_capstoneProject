using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Domain.Command.Auth.ForgotPassword;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
    public class ForgotPasswordHandler : AuthBaseHandler, IRequestHandler<ForgotPasswordCommand, ResponseViewModel>
    {
        private readonly IGmailSenderService _gmailSenderService;

        public ForgotPasswordHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config,
            SLMS.Data.DBContext.SLMSDBContext context, IGmailSenderService gmailSenderService)
            : base(unitOfWork, httpContext, config, context)
        {
            _gmailSenderService = gmailSenderService;
        }

        public async Task<ResponseViewModel> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Hãy nhập email của bạn!",
                        Data = null
                    };
                }

                //var user = await _unitOfWork.Users
                //    .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedDate == null);

                var user = await _unitOfWork.User.GetQueryable()
                        .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedDate == null);

                if (user == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Email không tồn tại",
                        Data = null
                    };
                }

                var newPassword = GenerateSecurePassword(10);

                var newPasswordHashed = BCrypt.Net.BCrypt.HashPassword(newPassword);

                user.Password = newPasswordHashed;

                await _unitOfWork.CommitAsync();

                try
                {

                    var subject = "[SLMS] Cấp lại mật khẩu đăng nhập";

                    var htmlBody = $@"
                        <p>Xin chào <strong>{user.FullName}</strong>,</p>

                        <p>Bạn vừa yêu cầu <strong>cấp lại mật khẩu</strong> cho tài khoản của bạn trên hệ thống <strong>SLMS</strong>.</p>

                        <p><u>Thông tin đăng nhập mới:</u><br/>
                        <strong>Email:</strong> {user.Email}<br/>
                        <strong>Mật khẩu mới:</strong> <b>{newPassword}</b></p>

                        <p>Vui lòng đăng nhập vào hệ thống và <strong>đổi mật khẩu ngay sau khi đăng nhập</strong> để đảm bảo an toàn cho tài khoản của bạn.</p>

                        <p>Nếu bạn không yêu cầu hành động này, vui lòng liên hệ quản trị viên hoặc bỏ qua email này.</p>

                        <p>Trân trọng,<br/>
                        <b>Hệ thống SLMS</b></p>
";

                    await _gmailSenderService.SendEmailHtmlAsync(user.Email, subject, htmlBody);

                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Mật khẩu mới đã được gửi về email của bạn",
                        Data = null
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = "Không thể gửi email: " + ex.Message,
                        Data = null
                    };
                }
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
