using hotelBooking.Application.Features.Client.Queries.TopDestination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Client
{
    [ApiController]
    public class ClientDashboardController : BaseController
    {
        [HttpGet("TopDestination")]
        [AllowAnonymous]
        public async Task<IActionResult> TopDestination([FromQuery] TopDestinationQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }
    }
}
