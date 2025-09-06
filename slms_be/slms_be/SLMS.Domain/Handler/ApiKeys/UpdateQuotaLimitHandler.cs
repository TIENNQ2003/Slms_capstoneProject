using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using System.ComponentModel.DataAnnotations;
using Training.Data.Infrastructure.Implementation;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class UpdateQuotaLimitHandler : ApiKeyBaseHandler, IRequestHandler<UpdateQuotaLimitCommand, ResponseViewModel>
    {
        public UpdateQuotaLimitHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateQuotaLimitCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var topics = _unitOfWork.Topic.GetQueryable().Where(t =>
                  t.IsActive == true && t.Status == StatusCrawling.Running // thêm điều kiện ở đây
               ).ToList();
                if(!topics.Any())
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Bạn không thể cập nhật vì dữ liệu đang được thu thập"
                    };
                }
                // 1. Validate input cơ bản
                var validationResult = ValidateInput(request);
                if (validationResult != null)
                {
                    return validationResult;
                }

                // 2. Kiểm tra API key tồn tại
                var apiKey = _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Id == request.Id);
                if (apiKey == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Api không tồn tại.",
                    };
                }

                // 3. Validate business logic
                var businessValidationResult = ValidateBusinessLogic(request);
                if (businessValidationResult != null)
                {
                    return businessValidationResult;
                }

                // 4. Cập nhật thông tin API key
                apiKey.ApiKey = EncryptionHelper.Encrypt(request.ApiKey, Key, IV);
                apiKey.QuotaLimit = request.QuotaLimit;
                apiKey.QuotaUsed = request.QuotaUsed;
                apiKey.LastCheckedAt = request.LastCheckedAt;
                apiKey.ExpiresAt = request.ExpiresAt;

                // 5. Tự động cập nhật status dựa trên quota và ngày hết hạn
                UpdateApiKeyStatus(apiKey, request);

                // 6. Lưu thay đổi
                _unitOfWork.ApiKey.Update(apiKey);
                await _unitOfWork.CommitAsync(cancellationToken);

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Cập nhật thành công.",
                };
            }
            catch (ValidationException ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = ex.Message
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi cập nhật API.",
                    Data = ex.Message
                };
            }
        }

        private ResponseViewModel ValidateInput(UpdateQuotaLimitCommand request)
        {
            var errors = new List<string>();

            // Validate API Key
            if (string.IsNullOrWhiteSpace(request.ApiKey))
            {
                errors.Add("Vui lòng điền mã API.");
            }
            else if (request.ApiKey.Length < 10)
            {
                errors.Add("Mã API phải có ít nhất 10 ký tự.");
            }

            // Validate QuotaLimit
            if (request.QuotaLimit <= 0)
            {
                errors.Add("Số lượt giới hạn phải lớn hơn 0.");
            }

            // Validate QuotaUsed
            if (request.QuotaUsed < 0)
            {
                errors.Add("Số lượt đã sử dụng không được âm.");
            }

            // Validate dates not null
            if (request.LastCheckedAt == null)
            {
                errors.Add("Vui lòng chọn ngày thanh toán cuối.");
            }

            if (request.ExpiresAt == null)
            {
                errors.Add("Vui lòng chọn ngày hết hạn.");
            }

            if (errors.Any())
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = string.Join(" ", errors)
                };
            }

            return null;
        }

        private ResponseViewModel ValidateBusinessLogic(UpdateQuotaLimitCommand request)
        {
            var errors = new List<string>();

            // Validate QuotaUsed không vượt quá QuotaLimit
            if (request.QuotaUsed > request.QuotaLimit)
            {
                errors.Add("Quota đã sử dụng không được vượt quá quota giới hạn.");
            }

            // Validate ExpiresAt phải lớn hơn ngày hiện tại
            if (request.ExpiresAt <= DateTime.Now)
            {
                errors.Add("Ngày hết hạn phải lớn hơn ngày hiện tại.");
            }

            // Validate LastCheckedAt phải nhỏ hơn ExpiresAt
            if (request.LastCheckedAt > request.ExpiresAt)
            {
                errors.Add("Ngày thanh toán cuối phải nhỏ hơn ngày hết hạn.");
            }

            // Validate ExpiresAt không quá xa trong tương lai (ví dụ: không quá 5 năm)
            if (request.ExpiresAt > DateTime.Now.AddYears(5))
            {
                errors.Add("Ngày hết hạn không được quá 5 năm kể từ hiện tại.");
            }

            // Validate LastCheckedAt không quá xa trong quá khứ (ví dụ: không quá 1 năm)
            if (request.LastCheckedAt < DateTime.Now.AddYears(-1))
            {
                errors.Add("Ngày thanh toán cuối không được quá 1 năm trước đây.");
            }

            // Validate QuotaLimit có giới hạn hợp lý (ví dụ: không quá 1 triệu)
            if (request.QuotaLimit > 1000000)
            {
                errors.Add("Số lượt giới hạn không được vượt quá 1,000,000.");
            }

            if (errors.Any())
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = string.Join(" ", errors)
                };
            }

            return null;
        }

        private void UpdateApiKeyStatus(SLMS.Entity.EntityModel.ApiKeys apiKey, UpdateQuotaLimitCommand request)
        {
            if (request.QuotaUsed >= request.QuotaLimit)
            {
                apiKey.Status = ApikeyStatus.Exceeded;
            }
            else if (request.QuotaUsed >= request.QuotaLimit * 0.9)
            {
                apiKey.Status = ApikeyStatus.Warning;
            }
            else
            {
                apiKey.Status = ApikeyStatus.OK;
            }
        }
    }
}