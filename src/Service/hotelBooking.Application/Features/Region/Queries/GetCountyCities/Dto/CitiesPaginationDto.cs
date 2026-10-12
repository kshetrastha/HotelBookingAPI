using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;

namespace hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto
{
    public class CitiesPaginationDto : PaginationModel
    {
        public CitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<CityDetailDto>();
        }
        public List<CityDetailDto> DataList { get; set; }
    }
}
