using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.SuperAdmin.PackageMaster.VehicleType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.PackageMaster;
public class VehicleTypeController : SuperAdminBaseController
{
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly ISubCategoryService _subCategoryService;

    public VehicleTypeController(IVehicleTypeService vehicleTypeService, ISubCategoryService subCategoryService)
    {
        _vehicleTypeService = vehicleTypeService;
        _subCategoryService = subCategoryService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _vehicleTypeService.GetAll(new VehicleTypePaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(VehicleTypePaginationModel model)
    {
        var data = await _vehicleTypeService.GetAll(model);
        return PartialView("_partialVehicleTypeList", data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create()
    {
        var model = new VehicleTypeDto();
        model.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        return PartialView("_partialCreateVehicleType", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(VehicleTypeDto model)
    {
        model.ProductCategory = "";
        var data = await _vehicleTypeService.Create(model);
        return Json(data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _vehicleTypeService.GetDetail(Id);
        data.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        return PartialView("_partialUpdateVehicleType", data);
    }

    [HttpPost]
    public async Task<IActionResult> Update(VehicleTypeDto model)
    {
        var data = await _vehicleTypeService.Update(model);
        return Json(data);
    }

    [HttpDelete]
    [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var data = await _vehicleTypeService.Delete(Id);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> Dropdown(string? Keyword)
    {
        var data = await _vehicleTypeService.Dropdown(Keyword);
        return Json(data);
    }
}
