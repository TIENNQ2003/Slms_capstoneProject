using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Settings;
using SLMS.Domain.Service.Interface.Settings;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ISettingService _settingService;
        public SettingsController(ISettingService settingService)
        {
            _settingService = settingService;
        }
        [HttpPost("CreateSetting")]
        public async Task<IActionResult> CreateSetting([FromBody] CreateSettingCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new CreateSettingCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _settingService.CreateSetting(model);
            return Ok(result);
        }
        [HttpPut("UpdateSetting/{id}")]
        public async Task<IActionResult> UpdateSetting(Guid id, [FromBody] UpdateSettingCommand model)
        {
            #region Parameter Validation
            if (model == null)
            {
                model = new UpdateSettingCommand();
                TryValidateModel(model);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            model.Id = id;
            var result = await _settingService.UpdateSetting(model);
            return Ok(result);
        }

        [HttpDelete("DeleteSetting/{id}")]
        public async Task<IActionResult> DeleteSetting(Guid id)
        {
            var model = new DeleteSettingCommand();
            model.Id = id;
            var result = await _settingService.DeleteSetting(model);
            return Ok(result);
        }
        [HttpGet("Listing")]
        public async Task<IActionResult> Listing([FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] string? type = null)
        {
            var model = new GetSettingsPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                Type = type,
            };
            var result = await _settingService.Listing(model);
            return Ok(result);
        }
    }
}
