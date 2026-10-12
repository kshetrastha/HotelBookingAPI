using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto
{
    public class PropertyPaginationDto : PaginationModel
    {
        public PropertyPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            PropertyList = new List<PropertyDto>();
        }
        public List<PropertyDto> PropertyList { get; set; }

    }
}
