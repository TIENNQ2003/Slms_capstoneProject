using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.UserSettings;

public class ViewUserCrawlSettingHandler : UserSettingBaseHandler, 
    IRequestHandler<ViewUserCrawlSettingCommand, PaginationSet<UserCrawlSettingViewModel>>
{
    protected readonly HttpClient _httpClient;

    public ViewUserCrawlSettingHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, HttpClient httpClient) :
        base(unitOfWork, httpContext)
    {
        _httpClient = httpClient;
    }

    public async Task<PaginationSet<UserCrawlSettingViewModel>> Handle(ViewUserCrawlSettingCommand request, CancellationToken cancellationToken)
    { 
        try
        {
            var userId = GetCurrentUserId();
            if (!Guid.TryParse(userId, out var userIdGuid))
            {
                return new PaginationSet<UserCrawlSettingViewModel>
                {
                    Items = new List<UserCrawlSettingViewModel>(),
                    TotalCount = 0,
                    PageIndex = 1,
                    Count = 0,
                    TotalPages = 0
                };
            }

            // Truy vấn tất cả SystemUserSettings, lọc theo Types nếu có
            var systemUserSettingsQuery = _unitOfWork.SystemUserSetting
                .GetQueryable();

            List<string> types = new List<string>() {"max_comment_per_post", "max_post_per_object", "max_post_per_crawl_topic"};
            systemUserSettingsQuery = systemUserSettingsQuery
                .Where(x => types.Contains(x.Type));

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

                return new UserCrawlSettingViewModel
                {
                    Id = systemSetting.Id,
                    Type = systemSetting.Type,
                    Name = systemSetting.Name,
                    Content = systemSetting.Content,
                    Description = systemSetting?.Description,
                    Value = userSetting?.Value ?? systemSetting?.DefaultValue, // Lấy userSetting.Value, nếu null thì lấy DefaultValue
                    IsActive = userSetting == null || userSetting.IsActive, // true nếu userSetting null hoặc IsActive là true
                    CrawlAll = userSetting?.Value == null
                };
            }).ToList();

            // Trả về PaginationSet
            return new PaginationSet<UserCrawlSettingViewModel>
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
            throw ex;
        }
    }
}