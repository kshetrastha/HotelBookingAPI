using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelRoomAmenitiesController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHotelRoomAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateHotelRoomAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody]GetHotelRoomAmenitiesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }        
        
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList([FromQuery] RoomAmenitiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
