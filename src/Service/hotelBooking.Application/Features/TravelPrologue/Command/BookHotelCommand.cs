using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class BookHotelCommand : TravelPrologueCheckoutModel, IRequest<ResponseModel<BookingOrder>>
    {
        public string UserId { get; set; } = null!;
        public string Currency { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal Surcharge { get; set; }

    }
}
