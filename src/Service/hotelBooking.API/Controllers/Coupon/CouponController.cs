using hotelBooking.Application.Features.Coupon.Command.CreateCouponDetail;
using hotelBooking.Application.Features.Coupon.Command.UpdateCouponDetail;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailQ;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Coupon;

public class CouponController : BaseController
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateCouponCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] CouponDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateCouponCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] CouponDetailListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
}
