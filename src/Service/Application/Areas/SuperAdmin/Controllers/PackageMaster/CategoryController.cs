using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.SuperAdmin.PackageMaster.Category;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.PackageMaster;
public class CategoryController : SuperAdminBaseController
{
    private readonly ICategoryService _categoryService;
    public CategoryController(ICategoryService CategoryService)
    {
        _categoryService = CategoryService;
    }

    [HttpGet]
    [HasPermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> Index()
    {
        var data = await _categoryService.GetAll(new CategoryPaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(CategoryPaginationModel model)
    {
        var data = await _categoryService.GetAll(model);
        return PartialView("_partialCategoryList", data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create()
    {
        return PartialView("_partialCreateCategory", new CategoryCreateModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateModel model)
    {
        var data = await _categoryService.Create(model);
        return Json(data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _categoryService.GetDetail(Id);
        return PartialView("_partialUpdateCategory", data);
    }

    [HttpPost]
    public async Task<IActionResult> Update(CategoryUpdateModel model)
    {
        var data = await _categoryService.Update(model);
        return Json(data);
    }

    [HttpDelete]
    [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var data = await _categoryService.Delete(Id);
        return Json(data);
    }
}
