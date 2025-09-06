using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ExportToPowerpoint;
using SLMS.Domain.Service.Interface.ExportToPowerpoint;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportToPowerpointsController:ControllerBase
    {
        private readonly IExportToPowerpointService _exportToPowerpointService;
        public ExportToPowerpointsController(IExportToPowerpointService exportToPowerpointService)
        {
            _exportToPowerpointService = exportToPowerpointService;
        }

        [HttpPost("export-powerpoint")]
        public async Task<IActionResult> ExportToPowerpoint([FromBody] ExportToPowerPointCommand model)
        {
            var result = await _exportToPowerpointService.ExportToPowerpoint(model);

            if (result.Data is byte[] fileBytes)
            {
                return File(fileBytes,
                            "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                            "report.pptx");
            }

            return BadRequest(result);
        }
    }
}
