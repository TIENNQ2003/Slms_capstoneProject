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
    public class UpdateApiKeyUserHandler : ApiKeyBaseHandler, IRequestHandler<UpdateApiKeyUserCommand, ResponseViewModel>
    {
        public UpdateApiKeyUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateApiKeyUserCommand request, CancellationToken cancellationToken)
        {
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
            entity.ApiKey = encryptedApi;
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
