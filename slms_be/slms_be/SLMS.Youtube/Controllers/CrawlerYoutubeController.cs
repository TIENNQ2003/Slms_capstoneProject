using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.CrawlerTiktok;
using SLMS.Domain.Command.CrawlerYoutube;
using SLMS.Domain.Service.Interface.CrawlerYoutube;

namespace SLMS.Youtube.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrawlerYoutubeController:ControllerBase
    {
        private readonly ICrawlerYoutubeService _crawlerYoutubeService;
        public CrawlerYoutubeController(ICrawlerYoutubeService crawlerYoutubeService)
        {
            _crawlerYoutubeService = crawlerYoutubeService;
        }

        [HttpPost("SearchKeyword")]
        public async Task<IActionResult> GetVideosSearchKeyword([FromBody] GetVideoByKeywordCommand request)
        {
            var result = await _crawlerYoutubeService.SearchVideosYoutubeByKeywordAsync(request);
            return Ok(result);
        }

        [HttpPost("SearchUrl")]
        public async Task<IActionResult> GetVideosSearchChannel([FromBody] GetUrlCommand request)
        {
            var result = await _crawlerYoutubeService.GetCommentsOfYoutubeVideosAsync(request);
            return Ok(result);
        }

        [HttpPost("SearchChannel")]
        public async Task<IActionResult> GetVideosSearchLink([FromBody] GetChannelCommand request)
        {
            var result = await _crawlerYoutubeService.GetChannelVideosYoutubeAsync(request);
            return Ok(result);
        }

        [HttpPost("Summarize")]
        public async Task<IActionResult> SummarizeVideo([FromBody] SummaryVideoCommand request)
        {
            var result = await _crawlerYoutubeService.SummarizeVideo(request);
            return Ok(result);
        }
    }
}
