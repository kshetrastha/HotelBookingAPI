using hotelBooking.Application.Features.GlobalConfiguration.Command.CreateGlobalSetting;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.GlobalConfiguration
{
    [Route("api/Setting/[controller]")]
    [Authorize]
    public class GlobalSettingController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateGlobalSettingCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllSettingQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
