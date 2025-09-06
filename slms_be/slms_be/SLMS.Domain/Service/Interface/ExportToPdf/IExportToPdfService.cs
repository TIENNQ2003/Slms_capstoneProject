using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPdf
{
    public interface IExportToPdfService
    {
        public Task<byte[]> ExportMediaCalculation(ExportMediaCalculationCommand request);
    }
}
