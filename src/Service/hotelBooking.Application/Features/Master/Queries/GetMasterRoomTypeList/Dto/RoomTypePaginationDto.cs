using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList.Dto
{
    public class RoomTypePaginationDto : PaginationModel
    {
        public RoomTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RoomTypeList = new List<RoomTypeDto>();
        }
        public List<RoomTypeDto> RoomTypeList { get; set; }

    }
}
