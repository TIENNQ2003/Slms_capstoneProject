using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.Service.Implementation.AdminStatistics.AdminSettings;
using SLMS.Domain.Service.Interface.AdminStatistics.AdminSettings;

namespace SLMS.API.Controllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    public class AdminSettingController : ControllerBase
    {
        private readonly IAdminSettingService _adminSettingService;
        public AdminSettingController(IAdminSettingService adminSettingService)
        {
            _adminSettingService = adminSettingService;
        }

        [HttpGet("system-setting")]
        public async Task<IActionResult> ListingSystemSetting([FromQuery] ListSystemSettingCommand model)
        {
            var result = await _adminSettingService.ListingSystemSetting(model);
            return Ok(result);
        }
        [HttpPut("system-setting")]
        public async Task<IActionResult> UpdateSystemSetting([FromBody] UpdateSystemSettingCommand model)
        {
            var result = await _adminSettingService.UpdateSystemSetting(model);
            return Ok(result);
        }
    }
}
