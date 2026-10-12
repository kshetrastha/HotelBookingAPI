using hotelBooking.Application.Features.Master.Command.CreateEBank;
using hotelBooking.Application.Features.Master.Command.DeleteEBank;
using hotelBooking.Application.Features.Master.Command.UpdateEBank;
using hotelBooking.Application.Features.Master.Queries.EBankDetail;
using hotelBooking.Application.Features.Master.Queries.EBankDropdown;
using hotelBooking.Application.Features.Master.Queries.EBankList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class EBankController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateEBankCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] EBankDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateEBankCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] EBankListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteEBankCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] EBankDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

    }
}
