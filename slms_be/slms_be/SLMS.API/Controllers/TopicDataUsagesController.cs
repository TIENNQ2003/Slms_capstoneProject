using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.Service.Interface.TopicDataUsages;

namespace SLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TopicDataUsagesController : ControllerBase
    {
        private readonly ITopicDataUsagesService _topicDataUsagesService;
        
        public TopicDataUsagesController(ITopicDataUsagesService topicDataUsagesService)
        {
            _topicDataUsagesService = topicDataUsagesService;
        }

        [HttpGet("UserDataConsume")]
        public async Task<IActionResult> GetUserDataConsume([FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10, [FromQuery] string? searchName = null)
        {
            var command = new SLMS.Domain.Command.TopicDataUsages.ViewUserDataConsumeCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchName = searchName
            };
            var result = await _topicDataUsagesService.GetUserDateConsume(command);
            return Ok(result);
        }

        [HttpGet("TopicDataConsume")]
        public async Task<IActionResult> GetTopicDataConsume([FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10, [FromQuery] string? searchName = null)
        {
            var command = new SLMS.Domain.Command.TopicDataUsages.ViewTopicDataConsumeCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchName = searchName
            };
            var result = await _topicDataUsagesService.GetTopicDataConsume(command);
            return Ok(result);
        }

        [HttpPost("UpdateTopicDataUsage")]
        public async Task<IActionResult> UpdateTopicDataUsage([FromBody] UpdateTopicDataUsageCommand command)
        {
            var result = await _topicDataUsagesService.UpdateUserDataConsumeByIds(command);
            return Ok(result);
        }
    }
}

