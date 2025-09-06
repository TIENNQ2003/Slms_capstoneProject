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
    public class UpdateApiKeyStatusHandler : ApiKeyBaseHandler, IRequestHandler<UpdateApiKeyStatusCommand, ResponseViewModel>
    {
        public UpdateApiKeyStatusHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateApiKeyStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _unitOfWork.ApiKey.GetQueryable().FirstOrDefault(x => x.Id == request.Id && x.IsActive);
                if (entity == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Api không tồn tại.",
                    };
                }
                entity.Status = request.Status;

                _unitOfWork.ApiKey.Update(entity);
                await _unitOfWork.CommitAsync(cancellationToken);
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Cập nhật thành công.",
                    Data = entity
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi cập nhật API.",
                    Data = ex.Message,
                };
            }
        }
    }
}
