using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.Helper.Email;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.AdminStatistics.AdminSettings
{
    public class UpdateSystemSettingsHandler : AdminSettingBaseHandler, IRequestHandler<UpdateSystemSettingCommand, ResponseViewModel>
    {
        public UpdateSystemSettingsHandler(IUnitOfWork unitOfWork, IOptions<EmailApiSettings> emailApiSettings) : base(unitOfWork, emailApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdateSystemSettingCommand request, CancellationToken cancellationToken)
        {
            if (request.Settings == null || request.Settings.Count == 0)
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Giá trị không được để trống"
                };
            }
            int count = 0;
            foreach (var item in request.Settings)
            {

                if (item.value <= 0)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = $"Giá trị không hợp lệ"
                    };
                }
                var setting = await _unitOfWork.SystemUserSetting.GetQueryable()
                    .FirstOrDefaultAsync(x => x.Type.Equals(item.Type));

                if (setting == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = $"Không tìm thấy cài đặt có tên '{item.Type}'"
                    };
                }
                setting.DefaultValue = (item.value).ToString();
                setting.UpdatedDate = DateTime.Now;
                _unitOfWork.SystemUserSetting.Update(setting);
            }
            await _unitOfWork.CommitAsync();
            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = $"Cập nhật cài đặt thành công",
            };
        }
    }
}
