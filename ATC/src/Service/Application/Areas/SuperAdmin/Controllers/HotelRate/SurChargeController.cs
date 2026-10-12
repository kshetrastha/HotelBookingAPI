using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Enum;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Surcharge;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class SurChargeController : SuperAdminBaseController
    {
        private readonly IInventoryService _inventoryService;
        private readonly IHotelRateService _hotelRateService;
        private readonly ISurChargeService _surChargeService;
        private readonly IHotelService _hotelService;
        private readonly IHotelCancellationService _hotelCancellationService;

        private readonly IMapper _mapper;

        public SurChargeController(IInventoryService inventoryService, IHotelRateService hotelRateService, ISurChargeService surChargeService,
            IHotelService hotelService, IHotelCancellationService hotelCancellationService, IMapper mapper)
        {
            _inventoryService = inventoryService;
            _hotelRateService = hotelRateService;
            _surChargeService = surChargeService;
            _hotelService = hotelService;
            _hotelCancellationService = hotelCancellationService;
            _mapper = mapper;
        }

        [HasPermission(DefaultActions.View, DefaultResource.RateSurCharge)]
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

        [HasPermission(DefaultActions.Create, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Create(Guid hotelId, Guid ratePlanId)
        {
            SurChargeCreateModel model = new SurChargeCreateModel();
            var data = await _hotelRateService.GetDetail(ratePlanId);
            model.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            model.SurchargeTypeList = await _surChargeService.GetSurchargeDropdown();
            model.RatePlanId = data.Id;
            model.StartDate = data.StartDate;
            model.EndDate = data.EndDate;
            return PartialView("_partialSurChargeAddUpdate", model);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Create(SurChargeCreateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data created!. Select at least one room type" };
            //model.HotelRoomTypeIds = JsonConvert.DeserializeObject<List<Guid>>(model.SelectedRoomTypes);
            if (model.ChargeFor == ChargeFor.Child)
                model.IsChild = true;
            if (model.HotelRoomTypeIds != null && model.HotelRoomTypeIds.Any())
                response = await _surChargeService.Create(model);
            return Json(response);
        }

        public async Task<IActionResult> GetDetail(Guid Id, Guid hotelId)
        {
            var data = await _surChargeService.GetDetail(Id);
            data.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            data.SurchargeTypeList = await _surChargeService.GetSurchargeDropdown();
            data.ChargeFor = data.IsChild ? ChargeFor.Child : ChargeFor.Adult;
            return PartialView("_partialSurChargeUpdate", data);
        }

        public async Task<IActionResult> GetList(Guid ratePlanId)
        {
            var data = await _surChargeService.GetAll(ratePlanId);
            return PartialView("_partialHotelSurchargeList", data);
        }
        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> Update(UpdateSurChargeModel model)
        {
            if (model.ChargeFor == (int)ChargeFor.Child)
                model.IsChild = true;
            var data = await _surChargeService.Update(model);
            return Json(data);
        }
        [HasPermission(DefaultActions.Delete, DefaultResource.RateSurCharge)]

        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _surChargeService.Delete(Id);
            return Json(data);
        }
        public async Task<IActionResult> EditSelecetd(Guid hotelId, string selelctedIds)
        {
            List<Guid> Ids = JsonConvert.DeserializeObject<List<Guid>>(selelctedIds);
            var data = await _surChargeService.GetDetailListById(Ids);
            var RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            var SurchargeTypeList = await _surChargeService.GetSurchargeDropdown();
            data.ForEach(x =>
            {
                x.RoomTypeList = RoomTypeList;
                x.SurchargeTypeList = SurchargeTypeList;
                x.ChargeFor = data.Select(x => x.IsChild == true ? ChargeFor.Child : ChargeFor.Adult).FirstOrDefault();
            });
            return PartialView("_partialSurchargeEditSelected", data);
        }
        [HasPermission(DefaultActions.Update, DefaultResource.RateSurCharge)]
        public async Task<IActionResult> UpdateList(UpdateSurchargeListUpdateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data updated!. Select at least one room type" };
            if (model.ChargeFor == (int)ChargeFor.Child)
                model.IsChild = true;
            if (model.HotelRoomTypeIds.Any())
                response = await _surChargeService.UpdateList(model);
            return Json(response);
        }

    }
}
