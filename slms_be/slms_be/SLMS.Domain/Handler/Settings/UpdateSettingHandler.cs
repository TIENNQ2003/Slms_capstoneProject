using MediatR;
using Microsoft.AspNetCore.Http;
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
    public class UpdateSettingHandler : SettingBaseHandler, IRequestHandler<UpdateSettingCommand, ResponseViewModel>
    {
        public UpdateSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<ResponseViewModel> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
        {
            var checkSetting = await CheckSettingExist(request.Id);
            if (!checkSetting)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Prompt không tồn tại",
                    Data = request
                };
            }
            var SettingToUpdate = await _unitOfWork.Setting.GetById(request.Id);
            if (SettingToUpdate != null)
            {
                SettingToUpdate.Type = request.Type;
                SettingToUpdate.Content = request.Content;
            }
            var result = await _unitOfWork.CommitAsync();
            var response = new ResponseViewModel();

            if (result > 0)
            {
                response = new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "cập nhật thành công",
                    Data = request
                };
            }
            else
            {
                response = new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Cập nhật thất bại",
                    Data = request
                };
            }

            return response;
        }
    }
}
