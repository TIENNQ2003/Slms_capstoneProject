using SLMS.Domain.Command.ExportPdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPdf
{
    public interface IExportReportService
    {
        Task<byte[]> GeneratePdfReportAsync(ExportReportQuery request);

    }
}
