using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.Notifications;
using SLMS.Domain.Service.Implementation.DataStorageNotification;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StorageNotificationController : ControllerBase
    {
      private readonly StorageNotificationService _storagenotificationService;

        public StorageNotificationController(StorageNotificationService storagenotificationService)
        {
            _storagenotificationService = storagenotificationService;
        }

        [HttpPost("notification")]
        public async Task<IActionResult> SendNotification([FromBody] CreateNotificationCommand command)
        {
            var result = await _storagenotificationService.SendNoticationAndEmail(command);

            return Ok(result);
        }


    }
}
