using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Features.PackageMaster.Queries.ActivityList.Dto;
public class ActivitiesPaginationDto : PaginationModel
{
    public ActivitiesPaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<MasterActivityDto>();
    }
    public List<MasterActivityDto> DataList { get; set; }
}
