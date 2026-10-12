using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelTransaction
{
    public class UpdateHotelTransactionCommand : IRequest<ResponseModel<string>>
    {
        public string BookingNumber { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
    }
}
