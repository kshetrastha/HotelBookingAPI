using hotelBooking.Application.Features.Master.Command.CreateRoomAttribute;
using hotelBooking.Application.Features.Master.Command.DeleteRoomAttribute;
using hotelBooking.Application.Features.Master.Command.UpdateRoomAttribute;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeDetail;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class RoomAttributeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRoomAttributeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetRoomAttributeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRoomAttributeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteRoomAttributeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetRoomAttributeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
