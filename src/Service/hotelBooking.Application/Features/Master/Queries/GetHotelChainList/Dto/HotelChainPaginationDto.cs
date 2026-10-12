using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelChainList.Dto
{
    public class HotelChainPaginationDto : PaginationModel
    {
        public HotelChainPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            HotelChainList = new List<HotelChainDto>();
        }
        public List<HotelChainDto> HotelChainList { get; set; }
    }
}
