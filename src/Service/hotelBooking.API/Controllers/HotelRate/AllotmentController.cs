using hotelBooking.Application.Features.HotelRates.Command.TopUpAllotment;
using hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSingleAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetRateAllotment;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class AllotmentController : BaseController
    {
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateAllotment)]
        public async Task<IActionResult> Update([FromBody] UpdateAllotmentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("TopUp")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateAllotment)]
        public async Task<IActionResult> TopUp([FromBody] TopUpAllotmentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdateSingle")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateAllotment)]
        public async Task<IActionResult> UpdateSingle([FromBody] UpdateSingleAllotmentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateAllotment)]
        public async Task<IActionResult> GetDetail([FromQuery] GetRatePlanAllotmentQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("List")]
        [AllowAnonymous]
        public async Task<IActionResult> List([FromQuery] RateAllotmentQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
