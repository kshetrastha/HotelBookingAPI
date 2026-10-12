using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList.Dto
{
    public class HotelBeddingTypePaginationDto : PaginationModel
    {
        public HotelBeddingTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            BeddingTypeList = new List<HotelBeddingTypeDto>();
        }
        public List<HotelBeddingTypeDto> BeddingTypeList { get; set; }
    }
}
