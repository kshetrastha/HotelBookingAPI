using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList.Dto
{
    public class RoomFacilitiesPaginationDto : PaginationModel
    {
        public RoomFacilitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RoomFacilitiesList = new List<RoomFacilitiesDto>();
        }
        public List<RoomFacilitiesDto> RoomFacilitiesList { get; set; }
    }
}
