using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.SurChargeType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class SurChargeTypeController : SuperAdminBaseController
    {

        private readonly ISurChargeTypeService _surChargeTypeService;
        public SurChargeTypeController(ISurChargeTypeService surChargeTypeService)
        {
            _surChargeTypeService = surChargeTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _surChargeTypeService.GetAll(new SurChargeTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(SurChargeTypePaginationModel model)
        {
            var data = await _surChargeTypeService.GetAll(model);
            return PartialView("_partialSurChargeTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateSurChargeType", new SurChargeTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SurChargeTypeCreateModel model)
        {
            var data = await _surChargeTypeService.Create(model);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _surChargeTypeService.GetDetail(Id);
            return PartialView("_partialUpdateSurChargeType", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(SurChargeTypeUpdateModel model)
        {
            var data = await _surChargeTypeService.Update(model);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _surChargeTypeService.Delete(Id);
            return Json(data);
        }

    }
}
