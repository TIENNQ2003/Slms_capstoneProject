using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Entity.EntityModel;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;
using Training.Data.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.Domain.Handler.UserSettings
{
    public class ViewUserSettingHandler : 
        UserSettingBaseHandler, 
        IRequestHandler<ViewUserSettingCommand, PaginationSet<UserSettingViewModel>>
    {
        protected readonly HttpClient _httpClient;

        public ViewUserSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, HttpClient httpClient) :
            base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
        }

        public async Task<PaginationSet<UserSettingViewModel>> Handle(ViewUserSettingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Lấy userId từ GetCurrentUserId
                var userId = GetCurrentUserId();
                if (!Guid.TryParse(userId, out var userIdGuid))
                {
                    return new PaginationSet<UserSettingViewModel>
                    {
                        Items = new List<UserSettingViewModel>(),
                        TotalCount = 0,
                        PageIndex = 1,
                        Count = 0,
                        TotalPages = 0
                    };
                }

                // Truy vấn tất cả SystemUserSettings, lọc theo Types nếu có
                var systemUserSettingsQuery = _unitOfWork.SystemUserSetting
                    .GetQueryable();

                if (request.Types != null && request.Types.Any())
                {
                    systemUserSettingsQuery = systemUserSettingsQuery
                        .Where(x => request.Types.Contains(x.Type));
                }

                var systemUserSettings = await systemUserSettingsQuery
                    .ToListAsync(cancellationToken);

                // Tạo danh sách UserSettingViewModel
                var userSettings = await _unitOfWork.UserSetting
                    .GetQueryable()
                    .Where(x => x.CreatedBy == userIdGuid)
                    .ToListAsync(cancellationToken);

                var viewModels = systemUserSettings.Select(systemSetting =>
                {
                    var userSetting = userSettings.FirstOrDefault(us => us.SystemUserSettingId == systemSetting.Id);

                    return new UserSettingViewModel
                    {
                        Id = systemSetting.Id,
                        Type = systemSetting.Type,
                        Name = systemSetting.Name,
                        Content = systemSetting.Content,
                        Value = userSetting?.Value ?? systemSetting?.DefaultValue,
                        Description = systemSetting?.Description,
                        IsActive = userSetting == null || userSetting.IsActive
                    };
                }).ToList();

                // Trả về PaginationSet
                return new PaginationSet<UserSettingViewModel>
                {
                    Items = viewModels,
                    TotalCount = viewModels.Count,
                    PageIndex = 1,
                    Count = viewModels.Count,
                    TotalPages = 1
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi chi tiết: {ex}");
                return new PaginationSet<UserSettingViewModel>
                {
                    Items = new List<UserSettingViewModel>(),
                    TotalCount = 0,
                    PageIndex = 1,
                    Count = 0,
                    TotalPages = 0
                };
            }
        }
    }
}