using hotelBooking.Application.Features.Master.Command.CreateSurchargeType;
using hotelBooking.Application.Features.Master.Command.DeleteSurChargeType;
using hotelBooking.Application.Features.Master.Command.UpdateSurChargeType;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDropdown;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class SurChargeTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateSurChargeTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }   
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateSurChargeTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] GetSurChargeTypeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        } 
        [HttpGet("GetDetails")]
        public async Task<IActionResult> GetDetails([FromQuery] GetSurChargeTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteSurChargeTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            return Ok(await Mediator.Send(new GetSurchargeTypeDropdownQuery()));
        }
    }
}
