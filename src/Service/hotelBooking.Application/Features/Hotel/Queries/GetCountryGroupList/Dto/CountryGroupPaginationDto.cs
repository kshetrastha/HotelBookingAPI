using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList.Dto
{
    public class CountryGroupPaginationDto : PaginationModel
    {
        public CountryGroupPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            CountryGroupList = new List<CountryWiseGroupDto>();
        }
        public List<CountryWiseGroupDto> CountryGroupList { get; set; }
    }
}
