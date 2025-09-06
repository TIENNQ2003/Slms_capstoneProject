using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.UserSettings;
using SLMS.Domain.Service.Interface.UserSettings;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserSettingsController : ControllerBase
    {
        private readonly IUserSettingService _userSettingService;
        
        public UserSettingsController(IUserSettingService userSettingService)
        {
            _userSettingService = userSettingService;
        }

        [HttpPost("ConfigUserSetting")]
        public async Task<IActionResult> ConfigUserSetting([FromBody] ConfigUserSettingCommand request)
        {
            var result = await _userSettingService.ConfigUserSetting(request);
            return Ok(result);
        }

        [HttpGet("ViewUserSetting")]
        public async Task<IActionResult> ViewUserSetting([FromQuery] ViewUserSettingCommand request)
        {
            var result = await _userSettingService.ViewUserSetting(request);
            return Ok(result);
        }
        
        [HttpGet("ViewUserCrawlSetting")]
        public async Task<IActionResult> ViewUserCrawlSetting()
        {
            var result = await _userSettingService
                .ViewUserCrawlSetting(new ViewUserCrawlSettingCommand());
            return Ok(result);
        }
        
        [HttpPost("ConfigUserCrawlSetting")]
        public async Task<IActionResult> ConfigUserCrawlSetting([FromBody]ConfigCrawlSettingsCommand request)
        {
            var result = await _userSettingService.ConfigUserCrawlSetting(request);
            return Ok(result);
        }
    }
}
