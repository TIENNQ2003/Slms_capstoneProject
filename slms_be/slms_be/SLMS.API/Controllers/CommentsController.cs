using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Comments;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Service.Interface.Comments;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController:ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost("Listing")]
        public async Task<IActionResult> Listing([FromBody] GetCommentByPostCommand model)
        {
            var result = await _commentService.GetCommentsByPostId(model);
            return Ok(result);
        }

    }
}
