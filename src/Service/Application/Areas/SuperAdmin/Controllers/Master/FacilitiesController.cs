using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.Facilities;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class FacilitiesController : SuperAdminBaseController
    {
        private readonly IFacilitiesService _facilitiesService;

        public FacilitiesController(IFacilitiesService facilitiesService)
        {
            _facilitiesService = facilitiesService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _facilitiesService.GetAll(new FacilitiesPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(FacilitiesPaginationModel model)
        {
            var data = await _facilitiesService.GetAll(model);
            return PartialView("_partialFacilitiesList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateFacilities", new FacilitiesCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(FacilitiesCreateModel model)
        {
            var response = await _facilitiesService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _facilitiesService.GetDetail(Id);
            return PartialView("_partialUpdateFacilities", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(FacilitiesUpdateModel model)
        {
            var response = await _facilitiesService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _facilitiesService.Delete(Id);
            return Json(data);
        }
    }
}
