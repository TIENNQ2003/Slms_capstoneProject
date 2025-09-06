using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class CreateApiKeyHandler : ApiKeyBaseHandler, IRequestHandler<CreateApiKeysCommand, ResponseViewModel>
    {
        public CreateApiKeyHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(CreateApiKeysCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.QuotaLimit <= 0 || request.QuotaUsed <= 0 || request.QuotaLimit >= int.MaxValue || request.QuotaUsed >= int.MaxValue)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Vui lòng nhập đúng định dạng.",
                        Data = null
                    };

                }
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

                var encryptedApiKey = EncryptionHelper.Encrypt(request.ApiKey, Key, IV);
                var model = new SLMS.Entity.EntityModel.ApiKeys
                {
                    Platform = request.Platform,
                    Type = request.Type,
                    ApiKey = encryptedApiKey,
                    QuotaLimit = request.QuotaLimit,
                    QuotaUsed = 0,
                    LastCheckedAt = DateTime.Now,
                    ExpiresAt = request.ExpiresAt,
                    ResetAt = DateTime.Now,
                    ResetCycle = request.ResetCycle,
                    Note = request.Note,
                    PaymentLink = request.PaymentLink,
                    UsageLink = request.UsageLink,
                    IsActive = true,
                    CreatedDate = request.CreatedDate,
                    CreatedBy = Guid.Parse(currentUserId),
                };
                _unitOfWork.ApiKey.Insert(model);
                await _unitOfWork.CommitAsync();
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Tạo thành công.",
                    Data = model
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi tạo API.",
                    Data = ex.Message
                };
            }
        }
    }
}
