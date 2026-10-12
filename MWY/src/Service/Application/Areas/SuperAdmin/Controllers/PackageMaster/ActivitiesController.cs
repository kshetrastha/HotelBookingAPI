using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.SuperAdmin.PackageMaster.Activity;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.PackageMaster;

public class ActivitiesController : SuperAdminBaseController
{
    private readonly IActivityService _activityService;
    public ActivitiesController(IActivityService ActivityService)
    {
        _activityService = ActivityService;
    }

    [HttpGet]
    [HasPermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> Index()
    {
        var data = await _activityService.GetAll(new ActivityPaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(ActivityPaginationModel model)
    {
        var data = await _activityService.GetAll(model);
        return PartialView("_partialActivityList", data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create()
    {
        return PartialView("_partialCreateActivity", new ActivityCreateModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(ActivityCreateModel model)
    {
        var data = await _activityService.Create(model);
        return Json(data);
    }

    [HttpGet]
    [HasPermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _activityService.GetDetail(Id);
        return PartialView("_partialUpdateActivity", data);
    }

    [HttpPost]
    public async Task<IActionResult> Update(ActivityUpdateModel model)
    {
        var data = await _activityService.Update(model);
        return Json(data);
    }

    [HttpDelete]
    [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var data = await _activityService.Delete(Id);
        return Json(data);
    }
}
