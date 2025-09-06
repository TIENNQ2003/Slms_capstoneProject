using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.CrawlerTiktok;
using SLMS.Domain.Service.Interface.CrawlerTiktok;

namespace SLMS.TiktokAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrawlerTiktoksController : ControllerBase
    {
        private readonly ICrawlerTiktokService _crawlerTiktokService;
        //private readonly IHttpContextAccessor _httpContext;
        //private readonly IProfileService _profileService;
        //private readonly JwtModel _jwt;
        //public CrawlerTiktoksController(ICrawlerTiktokService crawlertiktokService, IOptions<JwtModel> jwt, IProfileService profileService, IHttpContextAccessor httpContext)
        public CrawlerTiktoksController(ICrawlerTiktokService crawlerTiktokService)
        //public UserController(IUserService userService, IOptions<JwtModel> jwt, IProfileService profileService)
        {
            _crawlerTiktokService = crawlerTiktokService;
            //_jwt = jwt.Value;
            //_profileService = profileService;
            //_httpContext = httpContext;
        }
        [HttpPost("UserVideos")]
        public async Task<IActionResult> GetUserVideos([FromBody] GetUserVideosCommand request)
        {
            
                var result = await _crawlerTiktokService.GetUserVideosTiktokAsync(request);
                return Ok(result);
        }
        [HttpPost("Comments")]
        public async Task<IActionResult> GetUserVideos([FromBody] GetCommentTiktokCommand request)
        {

            var result = await _crawlerTiktokService.GetCommentsOfTiktokAsync(request);
            return Ok(result);
        }
        [HttpPost("SearchKeyword")]
        public async Task<IActionResult> GetVideosSearchKeyword([FromBody] GetVieoBykeywordCommand request)
        {

            var result = await _crawlerTiktokService.SearchVideosTiktokByKeywordAsync(request);
            return Ok(result);
        }
    }
}
