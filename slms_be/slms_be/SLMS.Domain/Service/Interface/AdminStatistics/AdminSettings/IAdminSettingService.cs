using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Service.Interface.AdminStatistics.AdminSettings
{
    public interface IAdminSettingService 
    {
        Task<ResponseViewModel> ListingSystemSetting(ListSystemSettingCommand request);
        Task<ResponseViewModel> UpdateSystemSetting(UpdateSystemSettingCommand request);
    }
}
