using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto
{
    public class HotelContactPersonPaginationDto : PaginationModel
    {
        public HotelContactPersonPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            ContactPersonList = new List<HotelContactPersonDto>();
        }
        public List<HotelContactPersonDto> ContactPersonList { get; set; }
    }
}
