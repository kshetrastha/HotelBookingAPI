using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities.Dto
{
    public class HotelRoomFacilitiesPaginationDto : PaginationModel
    {
        public HotelRoomFacilitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            Facilities = new List<HotelRoomFacilitiesDto>();
        }
        public List<HotelRoomFacilitiesDto> Facilities { get; set; }
    }
}
