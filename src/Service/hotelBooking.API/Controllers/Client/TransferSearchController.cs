using hotelBooking.Application.Features.Client.Command.CompleteTransferBooking;
using hotelBooking.Application.Features.Client.Command.CreateTransferBooking;
using hotelBooking.Application.Features.Client.Queries.ClientTransferDetail;
using hotelBooking.Application.Features.Client.Queries.TransferBookingDetail;
using hotelBooking.Application.Features.Client.Queries.TransferPaymentUrl;
using hotelBooking.Application.Features.Client.Queries.TransferPriceList;
using hotelBooking.Application.Features.Client.Queries.TransferPriceRangeSingle;
using hotelBooking.Application.Features.Client.Queries.TransferSearch;
using hotelBooking.Application.Features.Client.Queries.TransferSingleDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferFromPlace;
using hotelBooking.Application.Features.Transfer.Queries.TransferToPlace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Client;

public class TransferSearchController : BaseController
{
    [HttpGet("GetList")]
    [AllowAnonymous]
    public async Task<IActionResult> GetList([FromQuery] ClientTransferSearchQuery query)
    {
        query.Origin = GetOriginFromRequest() + "/";
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("Detail")]
    [AllowAnonymous]
    public async Task<IActionResult> Detail([FromBody] ClientTransferDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    //[HttpPost("Price")]
    //[AllowAnonymous]
    //public async Task<IActionResult> Price([FromBody] TransferPriceListQuery query)
    //{
    //    return Ok(await Mediator.Send(query));
    //}

    [HttpPost("Price")]
    [AllowAnonymous]
    public async Task<IActionResult> Price([FromBody] TransferPriceRangeSingleQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("SingleDetail")]
    [AllowAnonymous]
    public async Task<IActionResult> SingleDetail([FromQuery] TransferSingleDetailQuery query)
    {
        query.Origin = GetOriginFromRequest() + "/";
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("Book")]
    [Authorize]
    public async Task<IActionResult> Book([FromBody] CreateTransferBookingCommand query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("PaymentURL")]
    [Authorize]
    public async Task<IActionResult> PaymentURL([FromQuery] TransferPaymentUrlQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("CompleteBooking")]
    [Authorize]
    public async Task<IActionResult> CompleteBooking([FromBody] CompleteTransferBookingCommand query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("BookingDetail")]
    [AllowAnonymous]
    public async Task<IActionResult> BookingDetail([FromQuery] TransferBookingDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }


    [HttpGet("FromPlace")]
    [AllowAnonymous]
    public async Task<IActionResult> FromPlace([FromQuery] TransferFromPlaceQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("ToPlace")]
    [AllowAnonymous]
    public async Task<IActionResult> ToPlace([FromQuery] TransferToPlaceQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

}
