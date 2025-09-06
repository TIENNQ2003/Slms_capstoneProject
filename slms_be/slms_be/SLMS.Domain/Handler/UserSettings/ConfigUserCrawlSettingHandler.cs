using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.UserSettings
{
    public class ConfigUserCrawlSettingHandler : UserSettingBaseHandler, IRequestHandler<ConfigCrawlSettingsCommand, ResponseViewModel>
    {
        protected readonly HttpClient _httpClient;

        public ConfigUserCrawlSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext,
            HttpClient httpClient) :
            base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseViewModel> Handle(ConfigCrawlSettingsCommand requests, CancellationToken cancellationToken)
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
                        Data = requests
                    };
                }

                foreach (var request in requests.requests)
                {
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
                                Data = requests
                            };
                        }

                        // Tạo mới UserSettings
                        var newSetting = new Entity.EntityModel.UserSettings
                        {
                            Value = request.CrawlAll == true ? null : (request.Value ?? systemUserSetting.DefaultValue), // Nếu CrawlAll = true, Value = null; nếu không, lấy request.Value hoặc DefaultValue
                            SystemUserSettingId = systemUserSetting.Id,
                            CreatedBy = userIdGuid,
                            CreatedDate = DateTime.Now,
                            IsActive = request.IsActive ?? true // Mặc định true nếu không có IsActive
                        };

                        _unitOfWork.UserSetting.Insert(newSetting);
                    }
                    else
                    {
                        // Cập nhật UserSettings hiện có, chỉ sửa các trường không null
                        if (request.CrawlAll == true)
                        {
                            existingSetting.Value = null; // Nếu CrawlAll = true, đặt Value = null
                        }
                        else if (request.Value != null)
                        {
                            existingSetting.Value = request.Value; // Chỉ cập nhật nếu request.Value không null
                        }

                        if (request.IsActive.HasValue)
                        {
                            existingSetting.IsActive = request.IsActive.Value; // Cập nhật IsActive nếu có
                        }

                        _unitOfWork.UserSetting.Update(existingSetting);
                    }
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                var result = await _unitOfWork.CommitAsync();

                if (result > 0)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Cài đặt crawl đã được lưu thành công.",
                        Data = requests
                    };
                }
                else
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Lưu cài đặt crawl thất bại.",
                        Data = requests
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi chi tiết: {ex}");
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Lỗi khi lưu cài đặt: {ex.Message}",
                    Data = requests
                };
            }
        }
    }
}

