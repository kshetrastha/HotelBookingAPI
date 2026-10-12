using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList.Dto
{
    public class HotelSubChainPaginationDto : PaginationModel
    {
        public HotelSubChainPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            HotelSubChainList = new List<HotelSubChainDto>();
        }
        public List<HotelSubChainDto> HotelSubChainList { get; set; }

    }
}
