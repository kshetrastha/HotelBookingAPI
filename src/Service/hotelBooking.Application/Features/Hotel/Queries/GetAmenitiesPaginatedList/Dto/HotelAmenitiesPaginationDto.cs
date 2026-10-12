using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList.Dto
{
    public class HotelAmenitiesPaginationDto : PaginationModel
    {
        public HotelAmenitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            AnemitiesList = new List<HotelAmenitiesDto>();
        }
        public List<HotelAmenitiesDto> AnemitiesList { get; set; }
    }
}
