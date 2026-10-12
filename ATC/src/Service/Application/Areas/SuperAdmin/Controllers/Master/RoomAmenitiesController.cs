using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.RoomAmenities;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RoomAmenitiesController : SuperAdminBaseController
    {
        private readonly IRoomAmenitiesService _roomAmenitiesService;
        public RoomAmenitiesController(IRoomAmenitiesService roomAmenitiesService)
        {
            _roomAmenitiesService = roomAmenitiesService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _roomAmenitiesService.GetAll(new RoomAmenitiesPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RoomAmenitiesPaginationModel model)
        {
            var data = await _roomAmenitiesService.GetAll(model);
            return PartialView("_partialRoomAmenitiesList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRoomAmenities", new RoomAmenitiesCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomAmenitiesCreateModel model)
        {
            var response = await _roomAmenitiesService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _roomAmenitiesService.GetById(Id);
            return PartialView("_partialUpdateRoomAmenities", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoomAmenitiesUpdateModel model)
        {
            var response = await _roomAmenitiesService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roomAmenitiesService.Delete(Id);
            return Json(data);
        }
    }
}
