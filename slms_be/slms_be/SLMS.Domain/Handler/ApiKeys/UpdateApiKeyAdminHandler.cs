using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class UpdateApiKeyAdminHandler : ApiKeyBaseHandler, IRequestHandler<UpdateApiKeyAdminCommand, ResponseViewModel>
    {
        public UpdateApiKeyAdminHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateApiKeyAdminCommand request, CancellationToken cancellationToken)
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

            var encryptedApi = EncryptionHelper.Encrypt(request.ApiKey, Key, IV);
            var entity = _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Id == request.Id && x.IsActive);
            if (entity == null)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Api không tồn tại",
                };
            }
            entity.Platform = request.Platform;
            entity.Type = request.Type;
            entity.ApiKey = encryptedApi;
            entity.QuotaLimit = request.QuotaLimit;
            entity.QuotaUsed = request.QuotaUsed;
            entity.ExpiresAt = request.ExpiresAt;
            entity.ResetCycle = request.ResetCycle;
            entity.Note = request.Note;
            entity.PaymentLink = request.PaymentLink;
            entity.UsageLink = request.UsageLink;
            entity.UpdatedDate = DateTime.Now;

            _unitOfWork.ApiKey.Update(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Cập nhật thành công",
                Data = entity
            };
        }
    }
}
