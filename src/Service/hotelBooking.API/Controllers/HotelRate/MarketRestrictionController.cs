using hotelBooking.Application.Features.HotelRates.Command.UpdateMarketRestriction;
using hotelBooking.Application.Features.HotelRates.Queries.GetMarketRestriction;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class MarketRestrictionController : BaseController
    {
        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateMarketRestriction)]

        public async Task<IActionResult> GetList([FromQuery] GetMarketRestrictionQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateMarketRestriction)]

        public async Task<IActionResult> Update([FromBody] UpdateMarketRestrictionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
