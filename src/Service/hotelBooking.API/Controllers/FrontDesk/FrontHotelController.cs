using hotelBooking.Application.Features.FrontDesk.Queries.FrontDeskPriceList;
using hotelBooking.Application.Features.FrontDesk.Queries.ReservationDetail;
using hotelBooking.Application.Features.FrontDesk.Queries.ReservationRoomList;
using hotelBooking.Application.Features.FrontDesk.Queries.RoomNumberList;
using hotelBooking.Application.Features.FrontDesk.Queries.RoomTypeWithAllotment;
using hotelBooking.Application.Features.Hotel.Command.CreateDocumentList;
using hotelBooking.Application.Features.Hotel.Command.CreateSelfBooking;
using hotelBooking.Application.Features.Hotel.Command.FrontDeskReservation;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace hotelBooking.API.Controllers.FrontDesk;

public class FrontHotelController : BaseController
{
    [HttpGet("RoomList")]
    public async Task<IActionResult> RoomList([FromQuery] RoomTypeWithAllotmentQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("PriceList")]
    public async Task<IActionResult> PriceList([FromQuery] FrontDeskPriceListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("SelfBooking")]
    public async Task<IActionResult> SelfBooking(CreateSelfBookingCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("ReservationRoomList")]
    public async Task<IActionResult> ReservationRoomList([FromQuery] ReservationRoomListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> Reserve(FrontDeskReservationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("RoomNumber")]
    public async Task<IActionResult> RoomNumber([FromBody] RoomNumberListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("ReservationDetail")]
    public async Task<IActionResult> ReservationDetail(FrontDeskReservationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] ReservationDetailQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }


    [HttpPost("AddDocuments")]
    public async Task<IActionResult> AddDocuments(CreateDocumentListCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
