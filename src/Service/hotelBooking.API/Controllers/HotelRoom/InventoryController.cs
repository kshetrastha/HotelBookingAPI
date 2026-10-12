using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventory;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryConfiguration;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryInclusion;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateInventory;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateInventoryDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class InventoryController : BaseController
    {

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> GetDetail([FromQuery] GetInventoryDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> Update([FromBody] UpdateInventoryDetailCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> GetList([FromQuery] GetInventoryListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("UpdateList")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> UpdateList([FromBody] UpdateInventoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> Delete([FromQuery] DeleteInventoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetListForRate")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> GetListForRate([FromQuery] GetInventoryListForRateQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Configuration/Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> DeleteConfiguration([FromQuery] DeleteInventoryConfigurationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Inclusion/Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> DeleteInclusion([FromQuery] DeleteInventoryInclusionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        //[HttpPost("Create")]
        //public async Task<IActionResult> Create([FromBody] CreateInventoryCommand command)
        //{
        //    return Ok(await Mediator.Send(command));
        //}
    }
}
