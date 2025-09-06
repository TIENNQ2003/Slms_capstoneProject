using MediatR;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.Service.Interface.UserSettings;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;

namespace SLMS.Domain.Service.Implementation.UserSettings
{
    public class UserSettingService : IUserSettingService
    {
        private readonly IMediator _mediator;

        public UserSettingService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> ConfigUserSetting(ConfigUserSettingCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<UserSettingViewModel>> ViewUserSetting(ViewUserSettingCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<PaginationSet<UserCrawlSettingViewModel>> ViewUserCrawlSetting(ViewUserCrawlSettingCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> ConfigUserCrawlSetting(ConfigCrawlSettingsCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}