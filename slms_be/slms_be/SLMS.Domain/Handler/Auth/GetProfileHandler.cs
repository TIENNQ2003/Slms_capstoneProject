using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SLMS.Domain.Service.Interface.User;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Auth
{
    public class GetProfileHandler : AuthBaseHandler, IRequestHandler<GetProfileQuery, ResponseViewModel>
    {
        private readonly ICurrentUserService _currentUserService;

        public GetProfileHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config,
            SLMS.Data.DBContext.SLMSDBContext context, ICurrentUserService currentUserService)
            : base(unitOfWork, httpContext, config, context)
        {
            _currentUserService = currentUserService;
        }

        public async Task<ResponseViewModel> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
            try
            {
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



                var user = await _unitOfWork.User.GetQueryable()
                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId && u.DeletedDate == null);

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

                var profile =  new UserProfileViewModel
                {
                    Id = user.Id.ToString(),
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    Address = user.Address,
                    ImageUrl = user.ImageUrl,
                    MaxCrawlTime = user.MaxCrawlTime,
                    IsFreeTrial = user.IsFreeTrial,
                    Provider = user.Provider,
                    IsAdmin = user.IsAdmin
                };

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Lấy thông tin thành công",
                    Data = profile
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
