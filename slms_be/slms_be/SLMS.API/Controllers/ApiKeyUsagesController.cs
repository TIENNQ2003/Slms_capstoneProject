using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ApiKeyUsages;
using SLMS.Domain.Service.Interface.ApiKeyUsages;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiKeyUsagesController:ControllerBase
    {
        private readonly IApiKeyUsageService _apiKeyUsageService;
        public ApiKeyUsagesController(IApiKeyUsageService apiKeyUsageService)
        {
            _apiKeyUsageService = apiKeyUsageService;
        }

        [HttpPost("usages")]
        public async Task<IActionResult> CreateUsage([FromBody] CreateApiKeyUsageCommand model)
        {
            var result = await _apiKeyUsageService.CreateApiKeyUsage(model);  
            return Ok(result);
        }

        [HttpGet("statistic")]
        public async Task<IActionResult> GetUsageStatistic([FromQuery] GetApiKeyUsagesStatisticCommand model)
        {
            var result = await _apiKeyUsageService.GetApiKeyUsageStatistic(model);
            return Ok(result);
        }
    }
}
