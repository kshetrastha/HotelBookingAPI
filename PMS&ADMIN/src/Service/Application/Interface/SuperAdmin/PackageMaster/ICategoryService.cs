using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.Category;

namespace Application.Interface.SuperAdmin.PackageMaster;

public interface ICategoryService : ITransientService
{
    Task<CategoryPaginationModel> GetAll(CategoryPaginationModel model);
    Task<ResponseModel<string>> Create(CategoryCreateModel model);
    Task<ResponseModel<string>> Update(CategoryUpdateModel model);
    Task<CategoryDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Delete(Guid Id);
}
