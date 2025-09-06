using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.UserSettings;

namespace SLMS.Domain.Command.UserSettings
{
    public class ViewUserSettingCommand: 
        IRequest<PaginationSet<UserSettingViewModel>>
    {
        public List<string>? Types { get; set; }
    }
}