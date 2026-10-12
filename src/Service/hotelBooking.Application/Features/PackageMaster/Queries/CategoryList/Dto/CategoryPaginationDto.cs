using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Features.PackageMaster.Queries.CategoryList.Dto;
public class CategoryPaginationDto : PaginationModel
{
    public CategoryPaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<ProductCategoryDto>();
    }
    public List<ProductCategoryDto> DataList { get; set; }
}