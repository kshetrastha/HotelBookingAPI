using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.HotelPayment
{
    public class HotelPaymentCommand : IRequest<ResponseModel<string>>
    {
        public Guid BookingDetailId { get; set; }
    }
}
