using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;

namespace hotelBooking.Application.Features.Client.Queries.BookingList.Models
{
    public class BookingPaginationDto : PaginationModel
    {
        public BookingPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<BookingListDetailDto>();
        }
        public List<BookingListDetailDto> DataList { get; set; }
    }
}
