using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Service.Interface.Notifications;
using System.Threading.Tasks;

namespace SLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateNotificationCommand command)
        {
            var result = await _notificationService.CreateNotification(command);
            return Ok(result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateNotificationCommand command)
        {
            var result = await _notificationService.UpdateNotification(command);
            return Ok(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteNotificationCommand command)
        {
            var result = await _notificationService.DeleteNotification(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByUserId([FromQuery] int? pageIndex = null, [FromQuery] int? pageSize = null, [FromQuery] bool? filterType = null)
        {
            var command = new GetNotificationsByUserIdCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                FilterType = filterType
            };
            var result = await _notificationService.GetNotificationsByUserId(command);
            return Ok(result);
        }

        [HttpPut("update-read-status")]
        public async Task<IActionResult> UpdateReadStatus([FromBody] UpdateNotificationReadStatusCommand command)
        {
            var result = await _notificationService.UpdateNotificationReadStatus(command);
            return Ok(result);
        }
    }
} 