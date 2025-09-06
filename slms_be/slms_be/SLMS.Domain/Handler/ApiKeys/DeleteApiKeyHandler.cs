using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class DeleteApiKeyHandler : ApiKeyBaseHandler, IRequestHandler<DeleteApiKeysCommand, ResponseViewModel>
    {
        public DeleteApiKeyHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(DeleteApiKeysCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "401",
                        Message = "Người dùng không hợp lệ hoặc chưa đăng nhập.",
                    };
                }
                else
                {
                    var user = _unitOfWork.User.GetQueryable().FirstOrDefault(x => x.Id == Guid.Parse(currentUserId));
                    if (user.IsAdmin == false)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "401",
                            Message = "Người dùng không có quyền truy cập.",
                        };
                    }

                }

                var exist = _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Id == request.Id);
                if (exist == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Api không tồn tại.",
                    };
                }
                await _unitOfWork.ApiKey.Delete(exist);
                await _unitOfWork.CommitAsync(cancellationToken);
                return new ResponseViewModel
                {
                    StatusCode = "201",
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi xóa API.",
                    Data = ex.Message,
                };
            }
        }
    }
}
