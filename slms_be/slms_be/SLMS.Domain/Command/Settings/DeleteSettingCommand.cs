using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Settings
{
    public class DeleteSettingCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
