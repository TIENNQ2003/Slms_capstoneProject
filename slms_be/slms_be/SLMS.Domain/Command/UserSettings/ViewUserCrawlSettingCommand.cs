using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;

namespace SLMS.Domain.Command.UserSettings
{
    public class ViewUserCrawlSettingCommand : IRequest<PaginationSet<UserCrawlSettingViewModel>>
    {
    
    }
}
