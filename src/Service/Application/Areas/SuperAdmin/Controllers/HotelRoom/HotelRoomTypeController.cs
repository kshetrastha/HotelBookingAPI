using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.RoomNumber;
using Application.Models.SuperAdmin.HotelRoom.RoomType;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class HotelRoomTypeController : SuperAdminBaseController
    {
        private readonly IHotelRoomService _roomService;
        private readonly IHotelRoomNumberServices _hotelRoomNumberServices;

        public HotelRoomTypeController(IHotelRoomService roomService, IHotelRoomNumberServices hotelRoomNumberServices)
        {
            _roomService = roomService;
            _hotelRoomNumberServices = hotelRoomNumberServices;
        }

        public async Task<IActionResult> GetList(Guid HotelId)
        {
            var model = await _roomService.GetList(HotelId);
            return PartialView("_partialHotelRoomType", model);
        }

        [IgnoreAntiforgeryToken]
        [HttpPost]
        public async Task<IActionResult> Update(RoomTypeModel model)
        {
            var response = await _roomService.Update(model);
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> RoomList(Guid Id)
        {
            CreateUpdateHotelRoomNumber model = new();
            model.HotelRoomTypeId = Id;
            model.DataList = await _hotelRoomNumberServices.GetList(Id);
            return PartialView("_partialRoomTypeNumber", model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRoomNumber(Guid HotelRoomTypeId, List<HotelRoomNumberDto> DataList)
        {
            var response = await _hotelRoomNumberServices.Update(DataList, HotelRoomTypeId);
            return Json(response);
        }

        #region commentedSection
        //public async Task<IActionResult> Index()
        //{
        //    var hotelId = Guid.Parse("7B5FC026-F4B4-42E4-F040-08DC1261B136");
        //    var data = await _roomService.GetAll(hotelId);
        //    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        //        return PartialView("_partialHotelRoomTypeList", data);
        //    else
        //        return View(data);
        //}

        //[HttpPost]
        //public async Task<IActionResult> IndexAsync(RoomTypePaginationModel model)
        //{
        //    var data = await _roomService.GetAll(model);
        //    return View("_partialHotelRoomTypeList", data);
        //}

        //[HttpGet]
        //public async Task<IActionResult> Create()
        //{
        //    var hotelId = Guid.Parse("7B5FC026-F4B4-42E4-F040-08DC1261B136");
        //    RoomTypeCreateModel model = new RoomTypeCreateModel();
        //    model.HotelDetailsId = hotelId;
        //    model.RoomTypeList = await _roomService.GetDropdown(hotelId);
        //    return PartialView("_partialCreateHotelRoomType", model);
        //}

        //[HttpPost, FormValidator]
        //public async Task<IActionResult> Create(RoomTypeCreateModel model)
        //{
        //    var response = await _roomService.Create(model);
        //    return Json(response);
        //}
        //[HttpGet]
        //public async Task<IActionResult> GetDetail(Guid Id)
        //{
        //    var data = await _roomService.GetById(Id);
        //    return PartialView("_partialUpdateHotelRoomType", data);
        //}

        //[HttpPost, FormValidator]
        //public async Task<IActionResult> Update(RoomTypeUpdateModel model)
        //{
        //    var response = await _roomService.Create(model);
        //    return Json(response);
        //}
        #endregion
    }
}
