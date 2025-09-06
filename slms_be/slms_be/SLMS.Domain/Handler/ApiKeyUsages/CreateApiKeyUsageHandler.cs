using Castle.Core.Internal;
using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeyUsages
{
    public class CreateApiKeyUsageHandler : ApiKeyUsageBaseHandler, IRequestHandler<CreateApiKeyUsageCommand, ResponseViewModel>
    {
        public CreateApiKeyUsageHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(CreateApiKeyUsageCommand request, CancellationToken cancellationToken)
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
                var isAPiIdExist = _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Id == request.ApiKeyId);
                if (isAPiIdExist == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Api không tồn tại.",
                    };
                }
                var usage = new SLMS.Entity.EntityModel.ApiKeyUsages
                {
                    ApiKeyId = request.ApiKeyId,
                    Endpoint = request.Endpoint,
                    UsedUnit = request.UsedUnit,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = !string.IsNullOrEmpty(currentUserId) ? Guid.Parse(currentUserId) : Guid.Empty
                };

                _unitOfWork.ApiKeyUsage.Insert(usage);
                await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Thêm thành công.",
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi tạo mới API Usage.",
                    Data = ex.Message,
                };
            }
        }
    }
}