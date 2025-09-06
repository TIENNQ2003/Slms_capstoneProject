using Microsoft.AspNetCore.Mvc;
using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.ConsultationForm;
using SLMS.Domain.ViewModel;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultationController : ControllerBase
    {
        private IConsultationService _consultationService;

        public ConsultationController(IConsultationService consultationService)
        {
           _consultationService = consultationService;
        }


        [HttpPost("consultation")]
        public async Task<IActionResult> CreateConsultation([FromBody] CreateConsultationCommand request)
        {

            var result = await _consultationService.CreateConsultation(request);
            return Ok(result);
        }

        [HttpPost("supported-form")]
        public async Task<IActionResult> CreateSupportForm([FromBody] CreateSupportFormCommand request)
        {

            var result = await _consultationService.CreateSupportForm(request);
            return Ok(result);
        }

        [HttpGet("consultation")]
        public async Task<IActionResult> ListConsultations([FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            var model = new GetListConsultationCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var result = await _consultationService.GetListConsultations(model);

            return Ok(result);
        }

        [HttpGet("supported-form")]
        public async Task<IActionResult> ListSupportedForm([FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            var model = new GetListSupportedFormCommand
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var result = await _consultationService.GetListSupportedForm(model);

            return Ok(result);
        }

        [HttpGet("consultation/{id}")]
        public async Task<IActionResult> GetConsultationById(Guid id)
        {
            var model = new GetConsultationByIdCommand();

            model.Id = id;

            var result = await _consultationService.GetConsultationById(model);
            return Ok(result);

        }

        [HttpPut("consultation/{id}")]
        public async Task<IActionResult> UpdateConsultation( Guid id, [FromBody] UpdateConsultationCommand request)
        {
            var model = new UpdateConsultationCommand();

            model.Id = id;
            var result = await _consultationService.UpdateConsultation(model);

            return Ok(result);
        }

        [HttpPut("supported-form/{id}")]
        public async Task<IActionResult> UpdateSupportedForm(Guid id, [FromBody] UpdateSupportedFormCommand request)
        {
            var command = new UpdateSupportedFormWithIdCommand
            {
                Id = id,
                Status = request.Status
            };

            var result = await _consultationService.UpdateSupportedForm(command);
            return Ok(result);
        }

        [HttpDelete("consultation/{id}")]
        public async Task<IActionResult> DeleteConsultation(Guid id)
        {
            var model = new DeleteConsultationCommand();

            model.Id = id;

            var result = await _consultationService.DeleteConsultation(model);

            return Ok(result);
        }

        [HttpDelete("supported-form/{id}")]
        public async Task<IActionResult> DeleteSupportedForm(Guid id)
        {
            var model = new DeleteSupportedFormCommand();

            model.Id = id;

            var result = await _consultationService.DeleteSupportedForm(model);

            return Ok(result);
        }

    }
}
