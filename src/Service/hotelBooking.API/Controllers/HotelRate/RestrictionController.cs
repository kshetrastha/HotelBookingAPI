using hotelBooking.Application.Features.HotelRates.Command.CreateHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.DeleteHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.UpdateHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionListDetail;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class RestrictionController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Create([FromBody] CreateHotelRestrictionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateRestriction)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelRestrictionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdateList")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateRestriction)]

        public async Task<IActionResult> UpdateList(UpdateRestrictionListCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateRestriction)]

        public async Task<IActionResult> GetDetail([FromQuery] GetRestrictionDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetListDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateRestriction)]

        public async Task<IActionResult> GetListDetail([FromQuery] GetRestrictionListDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateRestriction)]

        public async Task<IActionResult> GetList([FromQuery] GetHotelRestrictionQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Delete([FromQuery] DeleteHotelRestrictionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
