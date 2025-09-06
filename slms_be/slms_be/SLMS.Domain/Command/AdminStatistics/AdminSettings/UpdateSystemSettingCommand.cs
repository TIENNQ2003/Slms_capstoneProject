using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.AdminStatistics.AdminSettings
{
    public class UpdateSystemSettingCommand : IRequest<ResponseViewModel>
    {
        public List<SettingItem> Settings { get; set; }
    }
    public class SettingItem
    {
        public string Type { get; set; }
        public int value { get; set; }
    }
}
