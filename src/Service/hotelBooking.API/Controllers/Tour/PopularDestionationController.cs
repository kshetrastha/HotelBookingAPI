using hotelBooking.Application.Features.Destination.Command.AddUpdatePopularDestination;
using hotelBooking.Application.Features.Destination.Queries.PopDestinationDetail;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Tour
{
    [Route("api/[controller]")]
    [Authorize]
    public class PopularDestinationController : BaseController
    {
        [HttpPost("AddUpdate")]
        public async Task<IActionResult> AddUpdate([FromBody] AddUpdatePopularDestinationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [AllowAnonymous]
        public async Task<IActionResult> GetList([FromBody] PopularDestinationPaginatedQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDetail([FromQuery] PopDestinationDetailQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }
    }
}
