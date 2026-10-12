using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    //[Authorize]
    public class HotelRoomAttributeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHotelRoomAttributeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList([FromQuery] HotelRoomAttributeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
