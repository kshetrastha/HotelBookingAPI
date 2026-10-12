using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateSelfBooking;

public class CreateSelfBookingCommand : BasicHotelSearchModel, IRequest<ResponseModel<string>>
{
    public Guid HotelDetailsId { get; set; }

    public decimal PaidAmount { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    public SelfBookingContactPersonDetailDto ContactPerson { get; set; } = new();
    public List<SelectedHotelRoomDto> RoomList { get; set; } = new();
}

