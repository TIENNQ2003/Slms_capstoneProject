using MediatR;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Settings;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Settings
{
    public class CreateSettingHandler : SettingBaseHandler, IRequestHandler<CreateSettingCommand, ResponseViewModel>
    {
        protected readonly HttpClient _httpClient;

        public CreateSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, HttpClient httpClient) : base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
        }
        public async Task<ResponseViewModel> Handle(CreateSettingCommand request, CancellationToken cancellationToken)
        {
            var checkSetting = await CheckSettingTypeExsit(request.Type);
            if (checkSetting)
            {
                return new ResponseViewModel
                {
                    StatusCode = "422",
                    Message = "Loại prompt này đã tồn tại",
                    Data = request
                };
            }
            
            var settingEntity = new SLMS.Entity.EntityModel.Settings
            {
                Type = request.Type,
                Content = request.Content,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            _unitOfWork.Setting.Insert(settingEntity);
            var result = await _unitOfWork.CommitAsync();
            var response = new ResponseViewModel();

            if (result > 0)
            {
                response = new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Thêm thành công",
                    Data = request
                };
            }
            else
            {
                response = new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Thêm thất bại",
                    Data = request
                };
            }

            return response;
        }
    }
}
