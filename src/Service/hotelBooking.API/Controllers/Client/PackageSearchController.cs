using hotelBooking.Application.Features.Package.Command.BookStaticPackage;
using hotelBooking.Application.Features.Package.Command.ClientStaticPriceDetail;
using hotelBooking.Application.Features.Package.Command.CompletePackageBooking;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageDetail;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageList;
using hotelBooking.Application.Features.Package.Queries.PackageBookingDetail;
using hotelBooking.Application.Features.Package.Queries.PackagePaymentURL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Client;
[ApiController]
public class PackageSearchController : BaseController
{
    [HttpGet("GetList")]
    [AllowAnonymous]
    public async Task<IActionResult> GetList([FromQuery] ClientStaticPackageListQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("Detail")]
    [AllowAnonymous]
    public async Task<IActionResult> Detail([FromQuery] ClientStaticPackageDetailQuery query)
    {
        query.Origin = GetOriginFromRequest() + "/";
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("PriceDetail")]
    public async Task<IActionResult> PriceDetail([FromQuery] ClientStaticPriceDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("Book")]
    [Authorize]
    public async Task<IActionResult> Book([FromBody] BookStaticPackageCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("PaymentURL")]
    [Authorize]
    public async Task<IActionResult> PaymentURL([FromQuery] PackagePaymentURLQuery command)
    {
        return Ok(await Mediator.Send(command));
    }
    
    [HttpGet("BookingDetail")]
    [Authorize]
    public async Task<IActionResult> BookingDetail([FromQuery] PackageBookingDetailQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("CompleteBooking")]
    [Authorize]
    public async Task<IActionResult> CompleteBooking([FromBody] CompletePackageBookingCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
