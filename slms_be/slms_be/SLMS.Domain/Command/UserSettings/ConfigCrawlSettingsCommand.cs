using MediatR;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.UserSettings
{
    public class ConfigCrawlSettingsCommand : IRequest<ResponseViewModel>
    {
        public List<ConfigCrawlSettingCommand> requests { get; set; }
    }
}

