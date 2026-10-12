using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RestrictionType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RestrictionTypeController : SuperAdminBaseController
    {
        private readonly IRestrictionTypeService _restrictionTypeService;
        public RestrictionTypeController(IRestrictionTypeService restrictionTypeService)
        {
            _restrictionTypeService = restrictionTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _restrictionTypeService.GetAllRestrictionType(new RestrictionTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RestrictionTypePaginationModel model)
        {
            var data = await _restrictionTypeService.GetAllRestrictionType(model);
            return PartialView("_partialRestrictionTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRestrictionType", new RestrictionTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RestrictionTypeCreateModel model)
        {
            var data = await _restrictionTypeService.Create(model);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _restrictionTypeService.GetDetail(Id);
            return PartialView("_partialUpdateRestrictionType", data.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RestrictionTypeUpdateModel model)
        {
            var data = await _restrictionTypeService.Update(model);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _restrictionTypeService.Delete(Id);
            return Json(data);
        }
    }
}
