using hotelBooking.Application.Features.HotelRates.Command.CreateHotelCancellation;
using hotelBooking.Application.Features.HotelRates.Command.DeleteCancellation;
using hotelBooking.Application.Features.HotelRates.Command.OverrideCancellation;
using hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList;
using hotelBooking.Application.Features.HotelRates.Command.UpdateHotelCancellation;
using hotelBooking.Application.Features.HotelRates.Queries.CheckCancellationPolicy;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationListDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class CancellationPolicyController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Create([FromBody] CreateHotelCancellationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Update([FromBody] UpdateHotelCancellationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdateList")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateCancellation)]

        public async Task<IActionResult> UpdateList(UpdateCancellationListCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateCancellation)]

        public async Task<IActionResult> GetDetail([FromQuery] GetCancellationDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetListDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateCancellation)]

        public async Task<IActionResult> GetListDetail([FromQuery] GetCancellationListDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateCancellation)]

        public async Task<IActionResult> GetList([FromQuery] GetHotelCancellationQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Delete([FromQuery] DeleteCancellationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("OverrideCancellation")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateCancellation)]

        public async Task<IActionResult> OverrideCancellation([FromBody] OverrideCancellationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("CheckCancellationPolicy")]
        public async Task<IActionResult> CheckCancellationPolicy([FromQuery] CheckCancellationPolicyQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
