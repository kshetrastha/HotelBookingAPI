using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.Property;
using Application.Models.SuperAdmin.Master.RoomAttribute;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RoomAttributeController : SuperAdminBaseController
    {
        private readonly IRoomAttributeService _roomAttributeService;  
        public RoomAttributeController(IRoomAttributeService roomAttributeService)
        {
            _roomAttributeService = roomAttributeService;   
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _roomAttributeService.GetAllRoomAttribute(new RoomAttributePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RoomAttributePaginationModel model)
        {
            var data = await _roomAttributeService.GetAllRoomAttribute(model);
            return PartialView("_partialRoomAttributeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRoomAttribute", new RoomAttributeCreateModel());
        }

        [HttpPost]

        public async Task<IActionResult> Create(RoomAttributeCreateModel model)
        {
            var response = await _roomAttributeService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _roomAttributeService.GetById(Id);
            return PartialView("_partialUpdateRoomAttribute", data);
        }

        public async Task<IActionResult> Update(RoomAttributeUpdateModel model)
        {
            var response = await _roomAttributeService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roomAttributeService.Delete(Id);
            return Json(data);
        }
    }
}
