using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList.Dto
{
    public class RoomAmenitiesPaginationDto : PaginationModel
    {
        public RoomAmenitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RoomAmenitiesList = new List<RoomAmenitiesDto>();
        }
        public List<RoomAmenitiesDto> RoomAmenitiesList { get; set; }
    }
}
