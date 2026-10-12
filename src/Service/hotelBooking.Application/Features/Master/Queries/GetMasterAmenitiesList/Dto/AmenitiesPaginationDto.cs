using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto
{
    public class AmenitiesPaginationDto : PaginationModel
    {
        public AmenitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            AmenitiesList = new List<AmenitiesDto>();
        }
        public List<AmenitiesDto> AmenitiesList { get; set; }
    }
}
