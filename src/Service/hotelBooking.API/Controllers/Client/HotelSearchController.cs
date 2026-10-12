using hotelBooking.Application.Features.Client.Command.CompleteBooking;
using hotelBooking.Application.Features.Client.Command.CompleteFreeBooking;
using hotelBooking.Application.Features.Client.Command.CreateBooking;
using hotelBooking.Application.Features.Client.Command.CreateSearchHistory;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Application.Features.Client.Queries.GetSearchHotel;
using hotelBooking.Application.Features.Client.Queries.HotelDetail;
using hotelBooking.Application.Features.Client.Queries.PaymentUrl;
using hotelBooking.Application.Features.Client.Queries.RoomConfirmation;
using hotelBooking.Application.Features.Client.Queries.RoomDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetBookingOrderStatus;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetBookingDetails;
using hotelBooking.Application.Features.Utilities.Command.CheckWkhtmltopdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Client;

[Authorize]
public class HotelSearchController : BaseController
{
    [HttpPost("Search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromBody] HotelSearchQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("Detail")]
    [AllowAnonymous]
    public async Task<IActionResult> Detail([FromBody] SearchHotelDetailQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("RoomDetail")]
    [AllowAnonymous]
    public async Task<IActionResult> RoomDetail([FromQuery] GetRoomDetailQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("RoomConfirmation")]
    [AllowAnonymous]
    public async Task<IActionResult> RoomConfirmation([FromBody] RoomConfirmationQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("CreateBooking")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("PaymentUrl")]
    public async Task<IActionResult> PaymentUrl([FromQuery] PaymentUrlQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
    /// <summary>
    /// for TP
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpGet("SenangPayUrlForTp")]
    public async Task<IActionResult> PaymentUrlTP([FromQuery] PaymentUrlForTravelPrologueQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
    [HttpPost("CompleteBooking")]
    public async Task<IActionResult> CompleteBooking([FromBody] CompleteBookingCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("CompleteFreeBooking")]
    public async Task<IActionResult> CompleteFreeBooking([FromBody] CompleteFreeBookingCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("BookingDetail")]
    public async Task<IActionResult> BookingDetail([FromQuery] BookingDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
    [HttpGet("BookingDetailForTp")]
    public async Task<IActionResult> BookingDetailForTp([FromQuery] GetBookingDetailsTP query)
    {
        return Ok(await Mediator.Send(query));
    }
    [HttpGet("CheckStatus")]
    public async Task<IActionResult> CheckStatus(string bookingOrderId)
    {
        return Ok(await Mediator.Send(new GetBookingOrderStatus { BookingOrderId = bookingOrderId }));
    }

    [HttpGet("Check")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckWkhtmltopdf([FromQuery] CheckWkhtmltopdfRequest request)
    {
        return Ok(await Mediator.Send(request));
    }

    [HttpPost("CreateSearchHistory")]
    public async Task<IActionResult> CreateSearchHistory([FromBody] CreateSearchHistoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
