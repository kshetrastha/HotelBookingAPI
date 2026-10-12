using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList.Dto;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.PackageMaster;
public interface IProductSubCategoryRepository : IRepositoryBase<ProductSubCategory>
{
    Task<int> Delete(Guid Id);
    Task<ProductSubCategoryDto> Detail(Guid Id);
    Task<SubCategoryPaginationDto> GetList(SubCategoryListQuery model);
}
