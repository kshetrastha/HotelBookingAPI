using hotelBooking.Application.Features.Master.Command.CreateRoomAmenities;
using hotelBooking.Application.Features.Master.Command.DeleteRoomAmenities;
using hotelBooking.Application.Features.Master.Command.UpdateRoomAmenities;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesDetail;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class RoomAmenitiesController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRoomAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetRoomAmenitiesDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRoomAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteRoomAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetRoomAmenitiesListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
