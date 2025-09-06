using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.UserSettings
{
    public class ConfigUserSettingHandler : UserSettingBaseHandler, IRequestHandler<ConfigUserSettingCommand, ResponseViewModel>
    {
        protected readonly HttpClient _httpClient;

        public ConfigUserSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext,
            HttpClient httpClient) :
            base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseViewModel> Handle(ConfigUserSettingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Lấy userId từ GetCurrentUserId
                var userId = GetCurrentUserId();
                if (!Guid.TryParse(userId, out var userIdGuid))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Không thể xác định người dùng.",
                        Data = request
                    };
                }

                // Kiểm tra xem cài đặt đã tồn tại chưa
                var existingSetting = await getSettingByUserIdAndType(request.Type, userId);

                if (existingSetting == null)
                {
                    // Tìm SystemUserSettings với Type tương ứng
                    var systemUserSetting = await _unitOfWork.SystemUserSetting
                        .FindAll(x => x.Type == request.Type)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (systemUserSetting == null)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "422",
                            Message = $"Không tìm thấy SystemUserSettings với Type {request.Type}.",
                            Data = request
                        };
                    }

                    // Tạo mới UserSettings
                    var newSetting = new Entity.EntityModel.UserSettings
                    {
                        Value = request.Value,
                        SystemUserSettingId = systemUserSetting.Id,
                        CreatedBy = userIdGuid,
                        CreatedDate = DateTime.Now
                    };

                    _unitOfWork.UserSetting.Insert(newSetting);
                }
                else
                {
                    // Cập nhật UserSettings hiện có, chỉ sửa các trường không null
                    if (request.Value != null)
                    {
                        existingSetting.Value = request.Value;
                    }

                    if (request.IsActive != null)
                    {
                        existingSetting.IsActive = request.IsActive.Value;
                    }
                    _unitOfWork.UserSetting.Update(existingSetting);
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                var result = await _unitOfWork.CommitAsync();

                // Kiểm tra kết quả
                if (result > 0)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Cài đặt người dùng đã được lưu thành công.",
                        Data = request
                    };
                }
                else
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Lưu cài đặt người dùng thất bại.",
                        Data = request
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Lỗi khi lưu cài đặt: {ex.Message}",
                    Data = request
                };
            }
        }
    }
}

