using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class HotelRateController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelRateService _hotelRateService;
        private readonly IInventoryService _inventoryService;
        private readonly IMapper _mapper;

        public HotelRateController(IHotelService hotelService, IHotelRateService hotelRateService, IInventoryService inventoryService, IMapper mapper)
        {
            _hotelService = hotelService;
            _hotelRateService = hotelRateService;
            _inventoryService = inventoryService;
            _mapper = mapper;
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelRate)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            var data = await _hotelService.GetDetail(hotelId);
            return View(data);
        }

        [HasPermission(DefaultActions.Create, DefaultResource.HotelRate)]
        public async Task<IActionResult> Create(Guid hotelId)
        {
            RatePlanModal modal = new() { HotelDetailsId = hotelId };
            return PartialView("_partialCreateRatePlan", modal);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.HotelRate)]
        public async Task<IActionResult> Create(RatePlanModal model)
        {
            var data = await _hotelRateService.Create(model);
            return Json(data);
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelRate)]
        public async Task<IActionResult> GetAll(Guid hotelId)
        {
            var model = await _hotelRateService.GetAll(hotelId);
            return View("_partialHotelRateList", model);
        }

        public async Task<IActionResult> GetRoomTypeList(Guid hotelId)
        {
            var data = await _hotelRateService.GetList(hotelId);
            return PartialView("_partialHotelRateDetail", data);
        }
    }
}
