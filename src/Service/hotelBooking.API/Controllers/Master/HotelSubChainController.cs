using hotelBooking.Application.Features.Master.Command.CreateHotelSubChain;
using hotelBooking.Application.Features.Master.Command.DeleteHotelSubChain;
using hotelBooking.Application.Features.Master.Command.UpdateHotelSubChain;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainDetail;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class HotelSubChainController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create([FromBody] CreateHotelSubChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail([FromQuery] GetHotelSubChainDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> Update([FromBody] UpdateHotelSubChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete([FromQuery] DeleteHotelSubChainCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetList([FromBody] GetHotelSubChainListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
