using hotelBooking.Application.Features.Hotel.Command.CreateHotelAmenities;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelAmenities;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAmenitiesList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelAmenitiesController : BaseController
    {
        #region Create Hotel Amenities
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> Create([FromBody] CreateHotelAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Update Hotel Amenities
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Get Amenities List
        //[HttpPost("GetList")]
        //public async Task<IActionResult> GetList([FromBody] GetAmenitiesPaginatedListQuery query)
        //{
        //    return Ok(await Mediator.Send(query));
        //}        
        
        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> GetList([FromQuery] GetHotelAmenitiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        #endregion

        #region Get Amenities Detail
        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> GetDetail([FromQuery] GetAmenitiesDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion
    }
}
