using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.Configuration;
using Application.Models.SuperAdmin.HotelRoom.RoomType;
using Application.Models.SuperAdmin.Master.RoomPhoto;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class HotelRoomController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelRoomService _hotelRoomService;

        public HotelRoomController(IHotelService hotelService, IHotelRoomService hotelRoomService)
        {
            _hotelService = hotelService;
            _hotelRoomService = hotelRoomService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelRoom)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            var data = await _hotelService.GetDetail(hotelId);
            return View(data);
        }

        [HasPermission(DefaultActions.Create, DefaultResource.HotelRoom)]
        [HttpGet]
        public async Task<IActionResult> Create(Guid hotelId)
        {
            var model = new HotelRoomTypeCreateModel();
            model.HotelDetailsId = hotelId;
            model.HotelBeddingType = (await _hotelRoomService.GetAllBedding(hotelId, null));
            return PartialView("_partialCreateHotelRoomType", model);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.HotelRoom)]
        public async Task<IActionResult> Create(HotelRoomTypeCreateModel model)
        {
            return Json(await _hotelRoomService.Create(model));
        }

        [HasPermission(DefaultActions.Update, DefaultResource.HotelRoom)]
        [HttpGet]
        public async Task<IActionResult> Edit(Guid roomTypeId)
        {
            var model = await _hotelRoomService.GetDetail(roomTypeId);
            model.HotelBeddingType = (await _hotelRoomService.GetAllBedding(model.HotelDetailsId, model.Id));
            return PartialView("_partialCreateHotelRoomType", model);
        }


        [HasPermission(DefaultActions.View, DefaultResource.HotelRoom)]
        public async Task<IActionResult> Master(Guid hotelId)
        {
            var data = await _hotelService.GetDetail(hotelId);
            return View(data);
        }

        public async Task<IActionResult> GetConfiguration(Guid hotelId)
        {
            var data = await _hotelRoomService.GetConfiguration(hotelId);
            return PartialView("_partialRoomBeddingConfiguration", data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelRoom)]
        public async Task<IActionResult> SaveConfiguration(BeddingConfigurationModel model)
        {
            var data = await _hotelRoomService.SaveConfiguration(model);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoomPhoto(Guid hotelId)
        {
            RoomPhotoPaginationModel model = new RoomPhotoPaginationModel();
            model.RoomPhotoDDL = await _hotelRoomService.GetAllRoomPhoto();
            model.RoomTypeList = await _hotelRoomService.GetAllRoomTypeList(hotelId);
            var data = await _hotelService.GetImageByCategoryId(new Guid(model.RoomTypeList?.FirstOrDefault()?.Value ?? new Guid().ToString()),
                                                                new Guid(model.RoomPhotoDDL?.FirstOrDefault()?.Value ?? new Guid().ToString()));
            model.fileList = data.Data;
            return PartialView("/Areas/SuperAdmin/Views/Hotel/_partialHotelRoomPhotos.cshtml", model);
        }
    }
}
