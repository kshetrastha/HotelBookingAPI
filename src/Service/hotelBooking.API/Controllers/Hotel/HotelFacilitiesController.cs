using hotelBooking.Application.Features.Hotel.Command.CreateHotelFacilities;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelFacilities;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilities;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelFacilitiesController : BaseController
    {
        #region Create Hotel Facilities
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> Create([FromBody] CreateHotelFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Update Hotel Facilities
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Get Facilities List
        [HttpPost("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> GetList([FromBody] GetHotelFacilitiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> GetList([FromQuery] GetHotelFacilitiesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion

    }
}
