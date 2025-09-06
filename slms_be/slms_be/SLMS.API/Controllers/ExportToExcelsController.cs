using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ExportToExcel;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Implementation.ExportToExcelService;
using SLMS.Domain.Service.Interface.ExportToExcel;
using SLMS.Domain.Service.Interface.Objects;
using static OpenQA.Selenium.PrintOptions;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportToExcelsController : ControllerBase
    {
        private readonly IExportToExcelService _exportToExcelService;
        //private readonly IHttpContextAccessor _httpContext;
        public ExportToExcelsController(IExportToExcelService exportToExcelService)
        {
            _exportToExcelService = exportToExcelService;
            //_httpContext = httpContext;
        }
            [HttpPost("ExportToExcelFile")]
            public async Task<IActionResult> ExportToExcelFile(ExportToExcelCommand model)
            {
                #region Parameter Validation
                //Parameter hasn't been initialized
                if (model == null)
                {
                    model = new ExportToExcelCommand();
                    TryValidateModel(model);
                }
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                #endregion

                var result = await _exportToExcelService.ExportToExcel(model);

                // ✅ Kiểm tra statusCode
                if (result.StatusCode != "200" || result.Data == null)
                {
                    // Trả về lỗi tùy theo logic phía service
                    return Ok(result);
                }

                var fileName = result.Data.ToString();
                var path = Path.Combine(Path.GetTempPath(), fileName);

                if (!System.IO.File.Exists(path))
                {
                    return NotFound(new
                    {
                        Message = "Không tìm thấy file đã export."
                    });
                }

                var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
    }
}
