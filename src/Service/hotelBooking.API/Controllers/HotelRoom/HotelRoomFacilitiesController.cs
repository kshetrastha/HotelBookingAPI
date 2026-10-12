using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomFacilitiesList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelRoomFacilitiesController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHotelRoomFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateHotelRoomFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList([FromQuery]RoomFacilitiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody]GetHotelRoomFacilitiesQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
