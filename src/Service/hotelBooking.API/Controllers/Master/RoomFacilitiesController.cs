using hotelBooking.Application.Features.Master.Command.CreateRoomFacilities;
using hotelBooking.Application.Features.Master.Command.DeleteRoomFacilities;
using hotelBooking.Application.Features.Master.Command.UpdateRoomFacilities;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesDetail;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class RoomFacilitiesController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRoomFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetRoomFacilitiesDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRoomFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetRoomFacilitiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteRoomFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
