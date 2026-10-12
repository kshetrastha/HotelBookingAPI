using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelBeddingTypeController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelRoom)]

        public async Task<IActionResult> Create([FromBody] CreateHotelBeddingTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelRoom)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelBeddingTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRoom)]

        public async Task<IActionResult> GetList([FromQuery] GetHotelBeddingListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }


        //[HttpPost("GetList")]
        //public async Task<IActionResult> GetList([FromBody] GetHotelBeddingTypeListQuery query)
        //{
        //    return Ok(await Mediator.Send(query));
        //}
    }
}
