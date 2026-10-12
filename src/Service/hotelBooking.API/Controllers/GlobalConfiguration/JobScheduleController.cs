using hotelBooking.Application.Features.JobSchedule.Command;
using hotelBooking.Application.Features.JobSchedule.Query;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.GlobalConfiguration
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobScheduleController : BaseController
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetJobScheduleListQuery()));
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddUpdateJobScheduleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await Mediator.Send(new GetJobScheduleByIdQuery { Id = id }));
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteJobScheduleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("TriggerJob")]
        public async Task<IActionResult> TriggerJob([FromBody] TriggerJobCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
