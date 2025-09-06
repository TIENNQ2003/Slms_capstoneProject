using MediatR;
using SLMS.Entity.EntityModel;
using System;
using SLMS.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Settings
{
    public class GetSettingsPaginationCommand : IRequest<PaginationSet<SLMS.Entity.EntityModel.Settings>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? Type { get; set; }
    }
}
