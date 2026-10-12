using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelList.Dto
{
    public class HotelPaginationModel : PaginationModel
    {
        public HotelPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            HotelList = new List<HotelDetailDto>();
        }
        public List<HotelDetailDto> HotelList { get; set; }
    }
}
