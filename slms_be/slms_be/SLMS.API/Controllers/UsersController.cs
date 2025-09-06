using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Service.Interface.Users;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _UserService;
        //private readonly IHttpContextAccessor _httpContext;
        public UsersController(IUsersService UserService)
        {
            _UserService = UserService;
            //_httpContext = httpContext;
        }
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new CreateUserCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _UserService.CreateUser(model);
            return Ok(result);
        }
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new ResetPasswordCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _UserService.ResetPassword(model);
            return Ok(result);
        }
        [HttpPut("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand model)
        {
            #region Parameter Validation
            if (model == null)
            {
                model = new UpdateUserCommand();
                TryValidateModel(model);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            model.Id = id;
            var result = await _UserService.UpdateUser(model);
            return Ok(result);
        }
        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var model = new GetUserByUserIdCommand();
            model.Id = id;
            var result = await _UserService.GetUserById(model);
            return Ok(result);
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var model = new DeleteUserCommand();
            model.Id = id; // Gán Id từ route vào model (nếu cần thiết)
            var result = await _UserService.DeleteUser(model);
            return Ok(result);
        }
        [HttpGet("Listing")]
        public async Task<IActionResult> Listing([FromQuery] int pageIndex, [FromQuery] int pageSize, [FromQuery] string? searchName = null)
        {
            var model = new GetUsersPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchName = searchName
            };
            var result = await _UserService.ListingUsers(model);
            return Ok(result);
        }
    }
}
