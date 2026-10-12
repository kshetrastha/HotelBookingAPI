using hotelBooking.Application.Features.GuideAndTips.Command.CreateTour;
using hotelBooking.Application.Features.GuideAndTips.Command.EditTour;
using hotelBooking.Application.Features.GuideAndTips.Command.UpdateContent;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetTourContent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Tour
{
    [Route("api/[controller]")]
    [Authorize]
    public class TourController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateTourCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit([FromBody] EditTourCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("UpdateContent")]
        public async Task<IActionResult> UpdateContent([FromBody] UpdateContentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [AllowAnonymous]
        public async Task<IActionResult> GetList([FromBody] GetPaginatedTourQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDetail([FromQuery] GetTourByIdQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetContent")]
        [AllowAnonymous]
        public async Task<IActionResult> GetContent([FromQuery] GetTourContentQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

    }
}
