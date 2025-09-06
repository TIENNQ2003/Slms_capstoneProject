using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Users
{
    public class ResetPasswordHandler : UserBaseHandler, IRequestHandler<ResetPasswordCommand, ResponseViewModel>
    {
        private readonly IGmailSenderService _gmailSenderService;

        private readonly IWebHostEnvironment _env;
        public ResetPasswordHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IGmailSenderService gmailSenderService, IWebHostEnvironment env) : base(unitOfWork, httpContext)
        {
            _gmailSenderService = gmailSenderService;
            _env = env;
        }

        public async Task<ResponseViewModel> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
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

                var newPlainPassword = GenerateRandomPassword();

                UserToUpdate.Password = BCrypt.Net.BCrypt.HashPassword(newPlainPassword);


                //await _gmailSenderService.InitializeAsync(_env);

                var subject = "[SLMS] Cấp lại mật khẩu đăng nhập";

                var htmlBody = $@"
<p>Xin chào <strong>{UserToUpdate.FullName}</strong>,</p>

<p>Bạn (hoặc quản trị viên) vừa yêu cầu <strong>cấp lại mật khẩu</strong> cho tài khoản của bạn trên hệ thống <strong>SLMS</strong>.</p>

<p><u>Thông tin đăng nhập mới:</u><br/>
<strong>Email:</strong> {UserToUpdate.Email}<br/>
<strong>Mật khẩu mới:</strong> <b>{newPlainPassword}</b></p>

<p>Vui lòng đăng nhập vào hệ thống và <strong>đổi mật khẩu ngay sau khi đăng nhập</strong> để đảm bảo an toàn cho tài khoản của bạn.</p>

<p>Nếu bạn không yêu cầu hành động này, vui lòng liên hệ quản trị viên hoặc bỏ qua email này.</p>

<p>Trân trọng,<br/>
<b>Hệ thống SLMS</b></p>
";

                await _gmailSenderService.SendEmailHtmlAsync(UserToUpdate.Email, subject, htmlBody);

                _unitOfWork.User.Update(UserToUpdate);
                var result = await _unitOfWork.CommitAsync();
                var responseViewModel = new ResponseViewModel();

                if (result > 0)
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Email cấp lại mật khẩu đã được gửi đi",
                        Data = request
                    };
                }
                else
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Gửi Email thất bại",
                        Data = request
                    };
                }
                return responseViewModel;
            }
            catch (Exception ex)
            {
                // Gợi ý: Log lỗi tại đây nếu bạn có hệ thống logging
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
