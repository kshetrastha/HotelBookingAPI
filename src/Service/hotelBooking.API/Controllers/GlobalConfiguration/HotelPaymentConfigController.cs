using hotelBooking.Application.Features.GlobalConfiguration.Command.CreateHotelPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.PaymentConfigDetail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.GlobalConfiguration
{
    [Route("api/Setting/[controller]")]
    [Authorize]
    public class HotelPaymentConfigController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHotelPaymentConfigCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateHotelPaymentConfigCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetAllPaymentConfigQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("Detail")]
        public async Task<IActionResult> Detail([FromQuery] PaymentConfigDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
