using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.BookingDetail
{
    public class BookingDetailQuery : IRequest<ResponseModel<ExendedBookingDetailDto>>
    {
        public string BookingId { get; set; }
    }
}
