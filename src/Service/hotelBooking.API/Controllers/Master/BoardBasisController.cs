using hotelBooking.Application.Features.Master.Command.CreateBoardBasis;
using hotelBooking.Application.Features.Master.Command.DeleteBoardBasis;
using hotelBooking.Application.Features.Master.Command.UpdateBoardBasis;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class BoardBasisController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateBoardBasisCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetBoardBasisDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateBoardBasisCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetBoardBasisListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteBoardBasisCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
