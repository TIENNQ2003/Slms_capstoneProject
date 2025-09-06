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
    public class DeleteSettingHandler : SettingBaseHandler, IRequestHandler<DeleteSettingCommand, ResponseViewModel>
    {
        public DeleteSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<ResponseViewModel> Handle(DeleteSettingCommand request, CancellationToken cancellationToken)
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
            var settingToDelete = await _unitOfWork.Setting.GetById(request.Id);
            if (settingToDelete != null)
            {
                //update User
                settingToDelete.IsActive = false;
            }
            _unitOfWork.Setting.Update(settingToDelete);
            var result = await _unitOfWork.CommitAsync();
            var response = new ResponseViewModel();

            if (result > 0)
            {
                response = new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Xóa thành công",
                    Data = request
                };
            }
            else
            {
                response = new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Xóa thất bại",
                    Data = request
                };
            }

            return response;
        }
    }
}
