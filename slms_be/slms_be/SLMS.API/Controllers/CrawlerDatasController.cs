using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.CrawlerData;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.CrawlerData;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrawlerDatasController : ControllerBase
    {
        private readonly ICrawlerDataService _crawlerDateService;
        //private readonly IHttpContextAccessor _httpContext;
        public CrawlerDatasController(ICrawlerDataService crawlerDateService)
        {
            _crawlerDateService = crawlerDateService;
            //_httpContext = httpContext;
        }
        [HttpPost("CrawlDataByTopicById/{id}")]
        public async Task<IActionResult> CrawlDataByTopicById( Guid id)
        {
            var model = new CrawlerDataCommand();
            model.TopicId = id; // Gán Id từ route vào model (nếu cần thiết)
            var result = await _crawlerDateService.CrawlerDateByTopicId(model);
            return Ok(result);
        }
    }
}
