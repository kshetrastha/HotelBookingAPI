using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList.Dto
{
    public class HotelFacilitiesPaginationDto : PaginationModel
    {
        public HotelFacilitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            HotelFacilitiesList = new List<HotelFacilitiesDto>();
        }
        public List<HotelFacilitiesDto> HotelFacilitiesList { get; set; }
    }
}
