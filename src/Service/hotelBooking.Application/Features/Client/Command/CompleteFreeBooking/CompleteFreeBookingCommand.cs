using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CompleteFreeBooking
{
    public class CompleteFreeBookingCommand : IRequest<ResponseModel<string>>
    {
        public string BookingNumber { get; set; }
    }
}
