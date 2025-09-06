using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using SLMS.Domain.Service.Interface.Topics;
using SLMS.Domain.ViewModel.Topic;
using System;
using System.Threading.Tasks;

namespace SLMS.TiktokAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;
        public TopicsController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTopicById(Guid id)
        {
            var result = await _topicService.GetTopicByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("Listing")]
        public async Task<IActionResult> Listing([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] string? searchName = null)
        {
            var query = new GetTopicsPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchName = searchName
            };
            var result = await _topicService.ListingTopics(query);
            return Ok(result);
        }

        [HttpPost("CreateTopic")]
        public async Task<IActionResult> CreateTopic([FromBody] CreateTopicCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new CreateTopicCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _topicService.CreateTopicAsync(model);
            return Ok(result);
        }

        [HttpPut("UpdateTopic/{id}")]
        public async Task<IActionResult> UpdateTopic(Guid id, [FromBody] UpdateTopicCommand model)
        {
            #region Parameter Validation
            if (model == null)
            {
                model = new UpdateTopicCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            model.Id = id;
            var result = await _topicService.UpdateTopicAsync(model);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("DeleteTopics")]
        public async Task<IActionResult> DeleteTopics([FromBody] DeleteTopicCommand model)
        {
            #region Parameter Validation
            if (model == null)
            {
                model = new DeleteTopicCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _topicService.DeleteTopicAsync(model);
            if (!result) return NotFound();
            return Ok(result);
        }

        [HttpDelete("ClearTopicsByIds")]
        public async Task<IActionResult> ClearTopicsByIds([FromBody] ClearTopicByIdsCommand request)
        {
            var result = await _topicService.ClearTopicByIdsAsync(request);
            return Ok(result);
        }
        
        [HttpDelete("ClearTopicsByDate")]
        public async Task<IActionResult> ClearTopicsByIds([FromBody] ClearTopicByCreatedDateBefore request)
        {
            var result = await _topicService.ClearTopicByCreateBeforeAsync(request);
            return Ok(result);
        }
    }
} 