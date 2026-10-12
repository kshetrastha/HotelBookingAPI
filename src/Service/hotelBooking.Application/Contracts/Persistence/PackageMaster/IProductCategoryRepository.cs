using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryList;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryList.Dto;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.PackageMaster;
public interface IProductCategoryRepository : IRepositoryBase<ProductCategory>
{
    Task<ProductCategoryDto> Detail(Guid Id);
    Task<int> Delete(Guid Id);
    Task<CategoryPaginationDto> GetList(CategoryListQuery model);

}
