using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.Service.Interface.MediaEffectSummary;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaEffectSummaryController : ControllerBase
    {
        private readonly IMediaEffectSummaryService _mediaEffectSummaryService; private readonly IUnitOfWork _unitOfWork;
        public MediaEffectSummaryController(IMediaEffectSummaryService mediaEffectSummaryService, IUnitOfWork unitOfWork)
        {
            _mediaEffectSummaryService = mediaEffectSummaryService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> RequestMediaEffectAnalysis([FromBody]GetMediaEffectSummaryByPostIdCommand request)
        {
            var result = await _mediaEffectSummaryService.GetMediaEffectSummary(request);
            return Ok(result);
        }

        [HttpGet("{postId}")]
        public async Task<IActionResult> GetMediaEffectSummary([FromRoute] GetMediaEffectSummaryByPostIdCommand request)
        {
            var post = await _unitOfWork.Post.GetById(request.PostId);
            if (post == null)
                return NotFound(new { message = "Bài đăng không tồn tại." });

            return Ok(new
            {
                summary = post.MediaEffectSummary,
                isReady = !string.IsNullOrWhiteSpace(post.MediaEffectSummary)
            });
        }
    }
}
