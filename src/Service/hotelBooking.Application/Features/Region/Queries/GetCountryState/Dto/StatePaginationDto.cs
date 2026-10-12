using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;

namespace hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto
{
    public class StatePaginationDto : PaginationModel
    {
        public StatePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<StateDetailDto>();
        }
        public List<StateDetailDto> DataList { get; set; }
    }
}
