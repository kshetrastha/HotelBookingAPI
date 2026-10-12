using hotelBooking.Application.Features.Master.Command.CreateProperty;
using hotelBooking.Application.Features.Master.Command.DeleteProperty;
using hotelBooking.Application.Features.Master.Command.UpdateProperty;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList;
using hotelBooking.Application.Features.Master.Queries.GetPropertyDetail;
using hotelBooking.Application.Features.Master.Queries.GetPropertyDropdown;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class PropertyController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreatePropertyCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetPropertyDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetPropertiesListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdatePropertyCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeletePropertyCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] GetPropertyDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
