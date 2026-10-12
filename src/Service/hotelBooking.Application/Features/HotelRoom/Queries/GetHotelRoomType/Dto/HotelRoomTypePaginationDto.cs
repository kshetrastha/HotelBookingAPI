using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto
{
    public class HotelRoomTypePaginationDto : PaginationModel
    {
        public HotelRoomTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RoomList = new List<HotelRoomTypeDto>();
        }
        public List<HotelRoomTypeDto> RoomList { get; set; }
    }
}
