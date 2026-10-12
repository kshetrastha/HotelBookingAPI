using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.SubCategory;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.PackageMaster;

public interface ISubCategoryService : ITransientService
{
    Task<SubCategoryPaginationModel> GetAll(SubCategoryPaginationModel model);
    Task<ResponseModel<string>> Create(SubCategoryCreateModel model);
    Task<ResponseModel<string>> Update(SubCategoryUpdateModel model);
    Task<SubCategoryDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Delete(Guid Id);

    Task<List<SelectListItem>> GetCategory(string keyword);
    Task<List<SelectListItem>> GetSubCategory(Guid categoryId, string keyword);
}
