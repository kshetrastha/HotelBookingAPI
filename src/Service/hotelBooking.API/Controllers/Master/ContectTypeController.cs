using hotelBooking.Application.Features.Master.Command.CreateContactType;
using hotelBooking.Application.Features.Master.Command.DeleteContactType;
using hotelBooking.Application.Features.Master.Command.UpdateContactType;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeDetails;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class ContectTypeController : BaseController
    {
        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetContactTypeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetContactTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetAllContactTypeQuery()));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateContactTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateContactTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteContactTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }


    }
}
