using hotelBooking.Application.Features.HotelRates.Command.CreateSurCharge;
using hotelBooking.Application.Features.HotelRates.Command.DeleteSurcharge;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurCharge;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurchargeListDetail;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class SurChargeController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Create([FromBody] CreateSurChargeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Update([FromBody] UpdateSurChargeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> GetList([FromQuery] GetSurChargeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> GetDetail([FromQuery] GetSurChargeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Delete([FromQuery] DeleteSurchargeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetListDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> GetListDetail([FromQuery] GetSurchargeListDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("UpdateList")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> UpdateList(UpdateSurchargeListCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
