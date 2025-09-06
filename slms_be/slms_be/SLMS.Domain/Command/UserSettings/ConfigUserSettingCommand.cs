using MediatR;
using SLMS.Domain.ViewModel;

namespace SLMS.Domain.Command.UserSettings
{
    public class ConfigUserSettingCommand: IRequest<ResponseViewModel>
    {
        public string Type { get; set; }
        public string? Value { get; set; }
        public bool? IsActive { get; set; }
    }    
}
