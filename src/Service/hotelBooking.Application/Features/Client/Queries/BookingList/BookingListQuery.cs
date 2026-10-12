using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Client.Queries.BookingList.Models;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.BookingList
{
    public class BookingListQuery : PaginationModel, IRequest<ResponseModel<BookingPaginationDto>>
    {
        public Guid? UserId { get; set; }
        public Guid? HotelDetailsId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool GetCurrentAppData { get; set; }
        public Guid? CurrentAppId { get; set; }
        public Guid? SelectedApp { get; set; }

    }
}
