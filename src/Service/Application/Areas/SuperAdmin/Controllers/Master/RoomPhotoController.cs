using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.RoomPhoto;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class RoomPhotoController : SuperAdminBaseController
    {
        private readonly IRoomPhotoService _roomPhotoService;
        public RoomPhotoController(IRoomPhotoService roomPhotoService)
        {
            _roomPhotoService = roomPhotoService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _roomPhotoService.GetAllRoomPhoto(new RoomPhotoPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RoomPhotoPaginationModel model)
        {
            var data = await _roomPhotoService.GetAllRoomPhoto(model);
            return PartialView("_partialRoomPhotoList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateRoomPhoto", new RoomPhotoCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomPhotoCreateModel model)
        {
            var response = await _roomPhotoService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _roomPhotoService.GetById(Id);
            return PartialView("_partialUpdateRoomPhoto", data);
        }

        public async Task<IActionResult> Update(RoomPhotoUpdateModel model)
        {
            var response = await _roomPhotoService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roomPhotoService.Delete(Id);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoomPhoto(Guid hotelId)
        {
            RoomPhotoPaginationModel model = new RoomPhotoPaginationModel();
            model.RoomPhotoDDL = await _roomPhotoService.GetAllRoomPhoto();
            return PartialView("_partialHotelRoomPhotos", model);
        }
    }
}
