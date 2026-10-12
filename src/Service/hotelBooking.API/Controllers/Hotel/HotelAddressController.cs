using hotelBooking.Application.Features.Hotel.Command.CreateHotelAddress;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelAddress;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelAddressController : BaseController
    {
        #region Create Hotel Address
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> Create([FromBody] CreateHotelAddressCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Update Hotel Address
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelAddressCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Get Address List
        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> GetList([FromQuery] GetHotelAddressListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion

        #region Get Address Detail

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> GetDetail([FromQuery] GetHotelAddressDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion
    }
}
