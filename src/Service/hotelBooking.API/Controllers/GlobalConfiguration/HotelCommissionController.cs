using hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelCommission;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllCommission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.GlobalConfiguration
{
    [Route("api/Setting/[controller]")]
    [Authorize]
    public class HotelCommissionController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] UpdateHotelCommissionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllCommissionQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
