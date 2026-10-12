using hotelBooking.Application.Features.Utilities.Queries.GetAvailableLocation;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Common
{
    public class UtilitiesController : BaseController
    {
        [HttpGet("AvailableLocation")]
        public async Task<IActionResult> AvailableLocation([FromQuery] GetAvailableLocationQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
