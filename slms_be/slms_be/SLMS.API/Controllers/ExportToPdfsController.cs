using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Service.Interface.ExportToPdf;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    public class ExportToPdfsController : ControllerBase
    {
        private readonly IExportToPdfService _exportToPdfService;

        private readonly IExportReportService _exportReportService;
        public ExportToPdfsController(IExportToPdfService exportToPdfService, IExportReportService exportReportService)
        {
            _exportToPdfService = exportToPdfService;
            _exportReportService = exportReportService;
        }

        [HttpPost("media-calculation")]
        public async Task<IActionResult> ExportMediaCalculation([FromBody] ExportMediaCalculationCommand model)
        {
            var zipBytes = await _exportToPdfService.ExportMediaCalculation(model);
            var fileName = "SLMS_Media_Calculation.zip";
            return File(zipBytes, "application/zip", fileName);
        }


        [HttpPost("export-pdf")]
        public async Task<IActionResult> ExportReport([FromBody] ExportReportQuery request)
        {
            var pdfBytes = await _exportReportService.GeneratePdfReportAsync(request);
            return File(pdfBytes, "application/pdf", "Báo_cáo_thu_thập_tin_tức.pdf");
        }
    }
}
    