using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAttribute;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class InventoryController : SuperAdminBaseController
    {
        private readonly IInventoryService _inventoryService;
        private readonly IHotelService _hotelService;


        public InventoryController(IInventoryService inventoryService, IHotelService hotelService, IMapper mapper)
        {
            _inventoryService = inventoryService;
            _hotelService = hotelService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelRoomInventoryModel model = new();
            var data = await _hotelService.GetName(hotelId);
            model.HotelId = data.HotelId;
            model.HotelName = data.HotelName;
            model.DataList = await _inventoryService.Get(hotelId);
            return View(model);
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> GetList(Guid hotelId)
        {
            var data = await _inventoryService.Get(hotelId);
            return View("_partialHotelRoomInventory", data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> Update(List<InventoryBasicUpdateModel> model)
        {
            var data = await _inventoryService.Update(model);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> GetDetail(Guid id)
        {
            var data = await _inventoryService.GetDetail(id);
            return View("_partialInventoryDetailUpdate", data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> UpdateDetail(InventoryDto model)
        {
            var data = await _inventoryService.UpdateDetail(model);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.HotelRoomInventory)]

        public async Task<IActionResult> DeleteInventoryConfig(Guid Id)
        {
            var data = await _inventoryService.DeleteConfiguration(Id);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> DeleteInventoryInclusion(Guid Id)
        {
            var data = await _inventoryService.DeleteInclusion(Id);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAttributeDetails(Guid id)
        {
            var data = await _inventoryService.GetAttributeDetails(id);
            return View("_partialHotelRoomAttribute", new HotelRoomAttributeCreateModal() { RoomAttributeList = data });

        }
        [HttpPost]
        [HasPermission(DefaultActions.Create, DefaultResource.HotelRoomInventory)]
        public async Task<IActionResult> SaveHotelRoomAttribute(HotelRoomAttributeCreateModal model)
        {
            var data = await _inventoryService.SaveHotelRoomAttribute(model);
            return Json(data);
        }
    }
}
