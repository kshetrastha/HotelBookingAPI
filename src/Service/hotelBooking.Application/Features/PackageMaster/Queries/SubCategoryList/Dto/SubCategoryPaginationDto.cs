using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList.Dto;
public class SubCategoryPaginationDto : PaginationModel
{
    public SubCategoryPaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<ProductSubCategoryDto>();
    }
    public List<ProductSubCategoryDto> DataList { get; set; }
}