using hotelBooking.Application.Features.ExternalHotelSurcharges.Command.CreateSurcharge;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Command.UpdateSurcharge;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetDetails;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.ExternalHotelSurcharge
{
    [Route("api/[controller]")]
    [Authorize]
    public class ExternalSurchargeController : BaseController
    {

        [HttpPost("Create")]
        //[MustHavePermission(DefaultActions.Create, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Create([FromBody] CreateExtSurchargeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("Update")]
        //[MustHavePermission(DefaultActions.Create, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Update([FromBody] UpdateSurchargeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetPaginated")]
        public async Task<IActionResult> GetPaginated([FromBody] GetPaginatedQuery Query)
        {
            return Ok(await Mediator.Send(Query));
        }
        [HttpGet("GetDetails")]
        public async Task<IActionResult> GetDetails([FromQuery] GetDetailsQuery Query)
        {
            return Ok(await Mediator.Send(Query));
        }
    }
}
