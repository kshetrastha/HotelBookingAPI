using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList.Dto;
public class VehicleTypePaginationDto : PaginationModel
{
    public VehicleTypePaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<VehicleTypeDto>();
    }
    public List<VehicleTypeDto> DataList { get; set; }
}

