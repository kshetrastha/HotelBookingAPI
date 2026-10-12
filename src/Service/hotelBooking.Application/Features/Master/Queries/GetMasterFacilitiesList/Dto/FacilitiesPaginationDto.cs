using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList.Dto
{
    public class FacilitiesPaginationDto : PaginationModel
    {
        public FacilitiesPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            FacilitiesList = new List<FacilitiesDto>();
        }
        public List<FacilitiesDto> FacilitiesList { get; set; }
    }
}
