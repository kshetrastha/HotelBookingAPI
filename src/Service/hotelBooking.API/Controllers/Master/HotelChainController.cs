using hotelBooking.Application.Features.Master.Command.CreateHotelChain;
using hotelBooking.Application.Features.Master.Command.DeleteHotelChain;
using hotelBooking.Application.Features.Master.Command.UpdateHotelChain;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainDetail;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class HotelChainController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create([FromBody] CreateHotelChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail([FromQuery] GetHotelChainDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> Update([FromBody] UpdateHotelChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete([FromQuery] DeleteHotelChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetList([FromBody] GetHotelChainListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
