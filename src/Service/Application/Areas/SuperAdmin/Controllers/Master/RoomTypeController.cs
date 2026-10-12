using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.RoomType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RoomTypeController : SuperAdminBaseController
    {
        private readonly IRoomTypeService _roomTypeService;
        public RoomTypeController(IRoomTypeService roomTypeService)
        {
            _roomTypeService = roomTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _roomTypeService.GetAllRoomType(new RoomTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RoomTypePaginationModel model)
        {
            var data = await _roomTypeService.GetAllRoomType(model);
            return PartialView("_partialRoomTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRoomType", new RoomTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomTypeCreateModel model)
        {
            var response = await _roomTypeService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _roomTypeService.GetById(Id);
            return PartialView("_partialUpdateRoomType", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoomTypeUpdateModel model)
        {
            var response = await _roomTypeService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roomTypeService.Delete(Id);
            return Json(data);
        }

    }
}
