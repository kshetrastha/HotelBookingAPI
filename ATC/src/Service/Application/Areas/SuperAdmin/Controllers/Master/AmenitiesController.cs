using Application.Interface.SuperAdmin.Master;
using Microsoft.AspNetCore.Mvc;
using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Models.SuperAdmin.Master.Amenities;
using Application.Authorization;
using Application.Constants;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class AmenitiesController : SuperAdminBaseController
    {
        private readonly IAmenitiesService _amenitiesService;

        public AmenitiesController(IAmenitiesService amenitiesService)
        {
            _amenitiesService = amenitiesService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _amenitiesService.GetAllAmenities(new AmenitiesPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(AmenitiesPaginationModel model)
        {
            var data = await _amenitiesService.GetAllAmenities(model);
            return PartialView("_partialAmenitiesList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _amenitiesService.GetAmenitiesById(Id);
            return PartialView("_partialUpdateAmenities", data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _amenitiesService.DeleteAmenities(Id);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAmenities(AmenitiesUpdateModel model)
        {
            var response = await _amenitiesService.UpdateAmenities(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateAmenities", new AmenitiesCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAmenities(AmenitiesCreateModel model)
        {
            var response = await _amenitiesService.CreateAmenities(model);
            return Json(response);
        }

    }
}
