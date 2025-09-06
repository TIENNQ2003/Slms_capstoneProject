using SLMS.Domain.Command.ExportToPowerpoint;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPowerpoint
{
    public interface IExportToPowerpointService
    {
        Task<ResponseViewModel> ExportToPowerpoint(ExportToPowerPointCommand request);
    }
}
