using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities.Dto
{
    public class HotelRoomAmenitiesPaginationDto : PaginationModel
    {
        public HotelRoomAmenitiesPaginationDto(PaginationSetting settings)
        {
            PaginationSetting = settings;
            AmenitiesList = new List<HotelRoomAmenitiesDto>();
        }
        public List<HotelRoomAmenitiesDto> AmenitiesList { get; set; }
    }
}
