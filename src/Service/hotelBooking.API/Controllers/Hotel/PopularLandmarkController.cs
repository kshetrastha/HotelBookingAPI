using hotelBooking.Application.Features.Hotel.Command.CreatePopularLandmark;
using hotelBooking.Application.Features.Hotel.Command.UpdatePopularLandmark;
using hotelBooking.Application.Features.Hotel.Queries.PopularLandmarkList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class PopularLandmarkController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> Create([FromBody] CreatePopularLandmarkCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> Update([FromBody] UpdatePopularLandmarkCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> GetList([FromQuery] GetPopularLandmarkListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
