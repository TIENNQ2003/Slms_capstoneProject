using SLMS.Domain.Command.Objects;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Domain.Command.ExportToExcel;

namespace SLMS.Domain.Service.Interface.ExportToExcel
{
    public interface IExportToExcelService
    {
        Task<ResponseViewModel> ExportToExcel(ExportToExcelCommand request);
    }
}
