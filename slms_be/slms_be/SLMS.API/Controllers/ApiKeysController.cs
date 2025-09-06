using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Service.Interface.ApiKeys;

namespace SLMS.API.Controllers
{
    [Route("api/api-key")]
    [ApiController]
    public class ApiKeysController : ControllerBase
    {
        private readonly IApiKeyService _apiKeyService;
        public ApiKeysController(IApiKeyService apiKeyService)
        {
            _apiKeyService = apiKeyService;
        }

        [HttpPost("/api/admin/api-key")]
        [Authorize]
        public async Task<IActionResult> CreateApiKey([FromBody] CreateApiKeysCommand model)
        {
            var result = await _apiKeyService.CreateApiKey(model);
            return Ok(result);
        }
        [HttpPut("/api/api-key/status/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateApiKeyStatus([FromRoute] Guid id, [FromBody] UpdateApiKeyStatusCommand model)
        {
            model.Id = id;
            var result = await _apiKeyService.UpdateApiKeyStatus(model);
            return Ok(result);
        }

        [HttpPut("/api/api-key/quota-limit/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateQuotaLimit([FromRoute] Guid id, [FromBody] UpdateQuotaLimitCommand model)
        {
            model.Id = id;
            var result = await _apiKeyService.UpdateQuotaLimit(model);
            return Ok(result);
        }

        [HttpPut("/api/admin/api-key/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateApiKeyAdmin([FromRoute] Guid id, [FromBody] UpdateApiKeyAdminCommand model)
        {
            model.Id = id;
            var result = await _apiKeyService.UpdateApiKeyAdmin(model);
            return Ok(result);
        }
        [HttpPut("/api/api-key/{id}")]
        public async Task<IActionResult> UpdateApiKeyUser([FromRoute] Guid id, [FromBody] UpdateApiKeyUserCommand model)
        {
            model.Id = id;
            var result = await _apiKeyService.UpdateApiKeyUser(model);
            return Ok(result);
        }

        [HttpDelete("/api/admin/api-key/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteApiKey([FromRoute] Guid id)
        {
            var command = new DeleteApiKeysCommand
            {
                Id = id
            };
            var result = await _apiKeyService.DeleteApiKey(command);
            return Ok(result);
        }
        [HttpGet("user")]
        public async Task<IActionResult> ListingUserApiKey([FromQuery] GetApiKeyUserPaginationCommand model)
        {
            var result = await _apiKeyService.GetApiKeyUserPagination(model);
            return Ok(result);
        }
        [HttpGet("/api/admin/api-key")]
        [Authorize]
        public async Task<IActionResult> ListingAdminApiKey([FromQuery] GetApiKeyAdminPaginationCommand model)
        {
            var result = await _apiKeyService.GetApiKeyAdminPagination(model);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApiKeyById([FromRoute] Guid id)
        {
            var model = new GetApiKeysByIdCommand
            {
                Id = id
            };
            var result = await _apiKeyService.GetApiKeyById(model);
            return Ok(result);
        }

        [HttpPost("check-status/{id}")]
        [Authorize]
        public async Task<IActionResult> CheckApiKeyStatus([FromRoute] Guid id)
        {
            var command = new CheckApiKeyStatusCommand
            {
                Id = id
            };
            var result = await _apiKeyService.CheckApiKeyStatus(command);
            return Ok(result);
        }
    }
}

