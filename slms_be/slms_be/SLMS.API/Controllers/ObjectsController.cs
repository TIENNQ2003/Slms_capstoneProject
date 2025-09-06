using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.Objects;
using SLMS.Entity.EntityModel;
using System.ComponentModel;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class ObjectsController : ControllerBase
    {
        private readonly IObjectsService _objectService;
        //private readonly IHttpContextAccessor _httpContext;
        public ObjectsController(IObjectsService objectService)
        {
            _objectService = objectService;
            //_httpContext = httpContext;
        }
        [HttpPost("CreateObject")]
        public async Task<IActionResult> CreateObject([FromBody] CreateObjectCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new CreateObjectCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _objectService.CreateObject(model);
            return Ok(result);
        }
        [HttpPut("UpdateObject/{id}")]
        public async Task<IActionResult> UpdateObject(Guid id, [FromBody] UpdateObjectCommand model)
        {
            #region Parameter Validation
            if (model == null)
            {
                model = new UpdateObjectCommand();
                TryValidateModel(model);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            model.Id = id; 
            var result = await _objectService.UpdateObject(model);
            return Ok(result);
        } 
        [HttpGet("GetObjectById/{id}")]
        public async Task<IActionResult> GetObjectById(Guid id)
        {
            var model = new GetObjectByIdCommand();
            model.Id = id;
            var result = await _objectService.GetObjectById(model);
            return Ok(result);
        }

        [HttpDelete("DeleteObject/{id}")]
        public async Task<IActionResult> DeleteObject(Guid id)
        {
            var model = new DeleteObjectCommand();
            model.Id = id; // Gán Id từ route vào model (nếu cần thiết)
            var result = await _objectService.DeleteObject(model);
            return Ok(result);
        }
        [HttpGet("Listing")]
        public async Task<IActionResult> Listing([FromQuery] int pageIndex, [FromQuery] int pageSize, [FromQuery] List<int>? platforms, [FromQuery] string? searchName = null, [FromQuery] string? Url = null)
        {
            var model = new GetObjectsPaginationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                Platforms = platforms,
                SearchName = searchName,
                Url = Url
            };
            var result = await _objectService.ListingObjects(model);
            return Ok(result);
        }
        [HttpPost("ImportExcelObject")]
        public async Task<IActionResult> ImportExcelObject([FromBody] ImportExcelObjectCommand model)
        {
            #region Parameter Validation
            //Parameter hasn't been initialized
            if (model == null)
            {
                model = new ImportExcelObjectCommand();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var result = await _objectService.ImportExcelObject(model);
            return Ok(result);
        }

    }
}
