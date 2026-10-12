using hotelBooking.Application.Features.HotelRates.Command.CreateRatePlan;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class RatePlanController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.HotelRate)]

        public async Task<IActionResult> Create([FromBody] CreateRatePlanCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        
        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelRate)]

        public async Task<IActionResult> Update([FromBody] UpdateRatePlanCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRate)]

        public async Task<IActionResult> GetList([FromQuery] GetAllRatePlanQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRate)]
        public async Task<IActionResult> GetDetail([FromQuery] GetRatePlanDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
