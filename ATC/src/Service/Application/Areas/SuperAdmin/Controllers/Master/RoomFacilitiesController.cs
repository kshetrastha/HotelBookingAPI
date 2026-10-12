using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.RoomFacilities;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RoomFacilitiesController : SuperAdminBaseController
    {
        private readonly IRoomFacilitiesService _roomFacilitiesService;

        public RoomFacilitiesController(IRoomFacilitiesService roomFacilitiesService)
        {
            _roomFacilitiesService = roomFacilitiesService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _roomFacilitiesService.GetAll(new RoomFacilitiesPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RoomFacilitiesPaginationModel model)
        {
            var data = await _roomFacilitiesService.GetAll(model);
            return PartialView("_partialRoomFacilitiesList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRoomFacilities", new RoomFacilitiesCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomFacilitiesCreateModel model)
        {
            var response = await _roomFacilitiesService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _roomFacilitiesService.GetDetail(Id);
            return PartialView("_partialUpdateRoomFacilities", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoomFacilitiesUpdateModel model)
        {
            var response = await _roomFacilitiesService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roomFacilitiesService.Delete(Id);
            return Json(data);
        }
    }
}
