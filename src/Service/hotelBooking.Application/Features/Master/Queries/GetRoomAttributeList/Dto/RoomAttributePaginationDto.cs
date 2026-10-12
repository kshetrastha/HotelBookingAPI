using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList.Dto
{
    public class RoomAttributePaginationDto : PaginationModel
    {
        public RoomAttributePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            AttributeList = new List<RoomAttributeDto>();
        }
        public List<RoomAttributeDto> AttributeList { get; set; }
    }
}
