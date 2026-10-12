using hotelBooking.Application.Features.Master.Command.CreateClientType;
using hotelBooking.Application.Features.Master.Command.DeleteBoardBasis;
using hotelBooking.Application.Features.Master.Command.DeleteClientType;
using hotelBooking.Application.Features.Master.Command.UpdateClientType;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class ClientTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateClientTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetClientTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateClientTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetClientTypeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteClientTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
