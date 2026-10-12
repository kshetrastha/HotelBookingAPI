using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.FrontDeskReservation;

public class FrontDeskReservationCommand : IRequest<ResponseModel<string>>
{
    public string BookingNumber { get; set; } = default!;
    public List<ReservationRoomListDetailModel> RoomList { get; set; } = new();
}