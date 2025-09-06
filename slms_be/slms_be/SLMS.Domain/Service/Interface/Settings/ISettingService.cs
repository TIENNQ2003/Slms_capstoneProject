using SLMS.Domain.Command.Objects;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Domain.Command.Settings;

namespace SLMS.Domain.Service.Interface.Settings
{
    public interface ISettingService
    {
        Task<ResponseViewModel> CreateSetting(CreateSettingCommand request);
        Task<ResponseViewModel> UpdateSetting(UpdateSettingCommand request);
        Task<ResponseViewModel> DeleteSetting(DeleteSettingCommand request);
        Task<PaginationSet<SLMS.Entity.EntityModel.Settings>> Listing(GetSettingsPaginationCommand request);
    }
}
