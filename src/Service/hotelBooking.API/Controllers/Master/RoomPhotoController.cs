using hotelBooking.Application.Features.Master.Command.CreateRoomPhoto;
using hotelBooking.Application.Features.Master.Command.DeleteRoomPhoto;
using hotelBooking.Application.Features.Master.Command.UpdateRoomPhoto;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoDetails;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[Controller]")]
    public class RoomPhotoController : BaseController
    {
        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetRoomPhotoListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetRoomPhotoDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetAllRoomPhotoQuery()));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRoomPhotoCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRoomPhotoCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteRoomPhotoCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
