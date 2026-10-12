using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;

namespace hotelBooking.Application.Features.Region.Queries.GetCountriesPaged.Dto
{
    public class CountriesPaginationModel : PaginationModel
    {
        public CountriesPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<CountryDetailDto>();
        }
        public List<CountryDetailDto> DataList { get; set; }
    }
}
