using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {

        private readonly IReportService _reportService;

        public ReportController(IReportService reportService) 
        
        { 
            _reportService = reportService;
         }


        [HttpPost("export-pdf")]
        public async Task<IActionResult> ExportPdf([FromBody] ExportPdfCommand command)
        {
            var pdfBytes = await _reportService.ExportPdf(command);
            return File(pdfBytes, "application/pdf", "baocao.pdf");
        }


        [HttpPost("email-setting")]
        public async Task<IActionResult> SendEmail([FromBody] SaveReportReceiversCommand command)
        {
           var result = await _reportService.sendEmail(command);
            return Ok(result);
        }

        [HttpDelete("report-receiver")]
        public async Task<IActionResult> DeleteReceiver([FromBody] DeleteReportReceiverCommand command)
        {
            var result = await _reportService.deleteReportReceiver(command);
            return Ok(result);
        }

        [HttpGet("settings-by-user-id")]
        public async Task<IActionResult> GetReportSettingsByUserId([FromQuery] GetReportSettingByUserIdQuery query)
        {
            var result = await _reportService.GetReportSettingsByUserId(query);
            return Ok(result);
        }
    }
}
