using hotelBooking.Application.Features.Master.Command.CreateMasterRoomType;
using hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities;
using hotelBooking.Application.Features.Master.Command.DeleteMasterRoomType;
using hotelBooking.Application.Features.Master.Command.UpdateMasterRoomType;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList;
using hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class RoomTypeController : BaseController
    {

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateMasterRoomTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetMasterRoomTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateMasterRoomTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteMasterRoomTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetMasterRoomTypeListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery]GetRoomTypeDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
