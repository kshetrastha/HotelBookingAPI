using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.HotelRestriction;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class HotelRestrictionController : SuperAdminBaseController
    {
        private readonly IInventoryService _inventoryService;
        private readonly IHotelRateService _hotelRateService;
        private readonly IHotelService _hotelService;
        private readonly IHotelCancellationService _hotelCancellationService;
        private readonly IMapper _mapper;
        private readonly IHotelRestrictionService _hotelRestrictionService;

        public HotelRestrictionController(IInventoryService inventoryService, IHotelRateService hotelRateService, IHotelService hotelService,
            IHotelCancellationService hotelCancellationService, IMapper mapper, IHotelRestrictionService hotelRestrictionService)
        {
            _inventoryService = inventoryService;
            _hotelRateService = hotelRateService;
            _hotelService = hotelService;
            _hotelCancellationService = hotelCancellationService;
            _mapper = mapper;
            _hotelRestrictionService = hotelRestrictionService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Index(Guid hotelId, Guid ratePlanId)
        {
            HotelRateCommonModal data = new();
            var hotelDetail = await _hotelService.GetDetail(hotelId);
            data.Id = hotelDetail.Id;
            data.Name = hotelDetail.Name;
            data.RatePlanId = ratePlanId;
            data.RoomTypeList = await _hotelRateService.GetList(hotelId);
            return View(data);
        }



        [HasPermission(DefaultActions.Create, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Create(Guid hotelId, Guid ratePlanId)
        {
            HotelRestrictionCreateModel model = new HotelRestrictionCreateModel();
            var data = await _hotelRateService.GetDetail(ratePlanId);
            model.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            model.RatePlanId = data.Id;
            model.StartDate = data.StartDate;
            model.EndDate = data.EndDate;
            return PartialView("_partialHotelRestrictionAdd", model);
        }


        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Create(HotelRestrictionCreateModel model)
        {
            var response = await _hotelRestrictionService.Create(model);
            return Json(response);
        }

        public async Task<IActionResult> GetList(Guid ratePlanId)
        {
            var data = await _hotelRestrictionService.GetList(ratePlanId);
            return PartialView("_partialHotelRetrictionList", data.Data);
        }

        public async Task<IActionResult> EditRestriction(Guid Id, Guid hotelId)
        {

            var data = await _hotelRestrictionService.GetDetail(Id);
            data.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            return PartialView("_partialHotelRestrictionEdit", data);
        }


        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Update(UpdateHotelRestrictionModel model)
        {
            var response = await _hotelRestrictionService.Update(model);
            return Json(response);
        }


        [HasPermission(DefaultActions.Delete, DefaultResource.RateRestriction)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _hotelRestrictionService.Delete(Id);
            return Json(data);
        }


        [HasPermission(DefaultActions.Update, DefaultResource.RateRestriction)]
        public async Task<IActionResult> EditSelected(Guid hotelId, string selelctedIds)
        {
            List<Guid> Ids = JsonConvert.DeserializeObject<List<Guid>>(selelctedIds);
            var data = await _hotelRestrictionService.EditSelected(Ids);
            var roomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            data.ForEach(x =>
            {
                x.RoomTypeList = roomTypeList;
            });
            return PartialView("_partialHotelRestrictionEditSelected", data);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.RateRestriction)]
        public async Task<IActionResult> UpdateList(UpdateRestrictionListModel model)
        {
            var response = await _hotelRestrictionService.UpdateList(model);
            return Json(response);
        }
    }
}
