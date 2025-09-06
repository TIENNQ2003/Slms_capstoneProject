using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Service.Implementation.Objects;
using SLMS.Domain.Service.Interface.Objects;
using SLMS.Domain.Service.Interface.Posts;
using SLMS.Entity.EntityModel;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPut("UpdatePost")]
        [Authorize]
        public async Task<IActionResult> UpdatePost([FromBody] UpdatePostCommand model)
        {

            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new UpdatePostCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var loginResult = await _postService.UpdatePost(model);
            return Ok(loginResult);
        }


        [HttpGet("GetPostById/{id}")]
        [Authorize]
        public async Task<IActionResult> GetPostById([FromRoute] Guid id)
        {
            var model = new GetPostByIdCommand();
            model.Id = id;
            var result = await _postService.GetPostById(model);
            return Ok(result);
        }

        [HttpGet("Listing")]
        [Authorize]
        public async Task<IActionResult> Listing(
            [FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] string? SearchTitle,
            [FromQuery] List<Guid>? TopicIds,
            [FromQuery] List<Guid>? ObjectIds,
            [FromQuery] List<Sentiment>? Sentiments,
            [FromQuery] List<MediaEffect>? MediaEffects,
            [FromQuery] List<MediaCrisis>? MediaCrises,
            [FromQuery] List<Platform>? Platforms,
            [FromQuery] DateTime? FromDate,
            [FromQuery] DateTime? ToDate,
            [FromQuery] string? SortField,
            [FromQuery] string? SortOrder = null
)
        {
            var model = new GetPostsPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchTitle = SearchTitle,
                TopicIds = TopicIds,
                ObjectIds = ObjectIds,
                Sentiments = Sentiments,
                MediaEffects = MediaEffects,
                MediaCrises = MediaCrises,
                Platforms = Platforms,
                FromDate = FromDate,
                ToDate = ToDate,
                SortField = SortField,
                SortOrder = SortOrder,
            };
            var result = await _postService.ListingPosts(model);
            return Ok(result);
        }

        [HttpGet("Free-Listing")]
        public async Task<IActionResult> ListingNoAuth(
            [FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] List<Platform>? Platforms)
        {
            var model = new GetPostsNoAuthPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                Platforms = Platforms,
            };
            var result = await _postService.ListingPostsNoAuth(model);
            return Ok(result);
        }
    }
}
