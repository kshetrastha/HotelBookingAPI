using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.SuperAdmin.PackageMaster.SubCategory;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.PackageMaster;
public class SubCategoryController : SuperAdminBaseController
{
    private readonly ISubCategoryService _subCategoryService;
    public SubCategoryController(ISubCategoryService SubCategoryService)
    {
        _subCategoryService = SubCategoryService;
    }

    [HttpGet]
    [HasPermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> Index()
    {
        var data = await _subCategoryService.GetAll(new SubCategoryPaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(SubCategoryPaginationModel model)
    {
        var data = await _subCategoryService.GetAll(model);
        return PartialView("_partialSubCategoryList", data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create()
    {
        var model = new SubCategoryCreateModel();
        model.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        return PartialView("_partialCreateSubCategory", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SubCategoryCreateModel model)
    {
        var data = await _subCategoryService.Create(model);
        return Json(data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _subCategoryService.GetDetail(Id);
        data.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        return PartialView("_partialUpdateSubCategory", data);
    }

    [HttpPost]
    public async Task<IActionResult> Update(SubCategoryUpdateModel model)
    {
        var data = await _subCategoryService.Update(model);
        return Json(data);
    }

    [HttpDelete]
    [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var data = await _subCategoryService.Delete(Id);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> GetCategory(string keyword)
    {
        var model = await _subCategoryService.GetCategory(keyword);
        return Json(model);
    }

    [HttpGet]
    public async Task<IActionResult> Dropdown(Guid Id, string keyword)
    {
        var model = await _subCategoryService.GetSubCategory(Id, keyword);
        return Json(model);
    }
}
