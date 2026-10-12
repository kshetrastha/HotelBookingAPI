using hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class ContactPersonController : BaseController
    {

        #region Create Hotel Contact Person
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelContactPerson)]

        public async Task<IActionResult> Create([FromBody] CreateHotelContactPersonCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Update Hotel Contact Person
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Update([FromBody] UpdateHotelContactPersonCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Get Contact Person List
        [HttpPost("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> GetList([FromBody] GetContactPersonListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion

        #region Get Contact Person Detail

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> GetDetail([FromQuery] GetContactPersonDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Delete([FromQuery] DeleteHotelContactPersonCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
