using hotelBooking.Application.Features.Master.Command.CreateRestrictionType;
using hotelBooking.Application.Features.Master.Command.DeleteRestrictionType;
using hotelBooking.Application.Features.Master.Command.UpdateRestrictionType;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDropdown;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class RestrictionTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRestrictionTypeComman command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRestrictionTypeComman command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetRestrictionTypeListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetRestrictionTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteRestrictionTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] GetRestrictionTypeDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

    }
}
