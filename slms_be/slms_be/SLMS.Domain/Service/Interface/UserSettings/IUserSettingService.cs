using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;

namespace SLMS.Domain.Service.Interface.UserSettings
{
    public interface IUserSettingService
    {
        Task<ResponseViewModel> ConfigUserSetting(ConfigUserSettingCommand request);
        Task<PaginationSet<UserSettingViewModel>> ViewUserSetting(ViewUserSettingCommand request);
        Task<PaginationSet<UserCrawlSettingViewModel>> ViewUserCrawlSetting(ViewUserCrawlSettingCommand request);
        Task<ResponseViewModel> ConfigUserCrawlSetting(ConfigCrawlSettingsCommand requests);
    }    
}
