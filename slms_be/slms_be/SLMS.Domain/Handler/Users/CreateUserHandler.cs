using BCrypt.Net;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Users
{
    public class CreateUserHandler : UserBaseHandler, IRequestHandler<CreateUserCommand, ResponseViewModel>
    {
        private readonly IGmailSenderService _gmailSenderService;

        private readonly IWebHostEnvironment _env;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        public CreateUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IGmailSenderService gmailSenderService, IWebHostEnvironment env, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext)
        {
            _gmailSenderService = gmailSenderService;
            _env = env;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
        }

        public async Task<ResponseViewModel> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkUser = await CheckUserExist(request.Email, request.Phone);
                if (checkUser)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "422",
                        Message = "Người dùng này đã tồn tại",
                        Data = request
                    };
                }

                var pass = GenerateRandomPassword();

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(pass);

               
                var UserEntity = new SLMS.Entity.EntityModel.Users
                {
                    Id = Guid.NewGuid(),
                    Email = request.Email,
                    Password = hashedPassword,
                    Phone = request.Phone,
                    FullName = request.FullName,
                    Address = request.Address,
                    //MaxCrawlTime=3,
                    IsAdmin = false,
                };
                //await _gmailSenderService.InitializeAsync(_env);

                var htmlBody = $@"
        <p>Xin chào <strong>{request.FullName}</strong>,</p>
        <p>Tài khoản của bạn đã được tạo thành công trên hệ thống <strong>SLMS</strong>.</p>
        <p><u>Thông tin đăng nhập tạm thời:</u><br/>
        Email: <strong>{request.Email}</strong><br/>
        Mật khẩu: <strong>{pass}</strong></p>
        <p>Vui lòng đăng nhập và thay đổi mật khẩu ngay sau lần đăng nhập đầu tiên để đảm bảo an toàn thông tin cá nhân.</p>
        <p>Nếu bạn không yêu cầu tạo tài khoản, vui lòng bỏ qua email này hoặc liên hệ quản trị viên.</p>
        <p>Trân trọng,<br/>
        <strong>Hệ thống SLMS</strong></p>
        ";

                await _gmailSenderService.SendEmailHtmlAsync(request.Email, "Thông tin tài khoản từ SLMS", htmlBody);

                _unitOfWork.User.Insert(UserEntity);
                //await _unitOfWork.CommitAsync();
                //var walletUser = new Wallets
                //{
                //    UserId = UserEntity.Id,
                //    Balance = 0,
                //};
                //  _unitOfWork.Wallet.Insert(walletUser);
                var result = await _unitOfWork.CommitAsync();
                var responseViewModel = new ResponseViewModel();

                if (result > 0)
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Thêm thành công, Vui lòng thông báo với người dùng check email để lấy mật khẩu đăng nhập",
                        Data = request
                    };
                }
                else
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Thêm thất bại",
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
