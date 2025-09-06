using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Objects
{
    public class GetObjectByIdHandler : ObjectBaseHandler, IRequestHandler<GetObjectByIdCommand, ResponseViewModel>
    {
        public GetObjectByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, tiktokApiSettings, httpClient)
        {
        }
        public async Task<ResponseViewModel> Handle(GetObjectByIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkObject = await CheckObjectExistByID(request.Id);
                if (!checkObject)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Đối tượng không tồn tại",
                        Data = request
                    };
                }
                var entity = await _unitOfWork.Object.GetById(request.Id);
                var result = new ObjectViewModel
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Url = entity.Url,
                    ObjectPlatform = entity.ObjectPlatform,
                    Type = entity.Type,
                    CreatedDate = entity.CreatedDate,
                    IsActive = entity.IsActive
                };
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Data = result
                }; ;
            }
            catch (Exception ex)
            {
                // Gợi ý log lỗi tại đây nếu có ILogger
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
