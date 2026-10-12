using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Enum;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Chargeables;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class RateDetailController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelRateService _hotelRateService;
        private readonly IInventoryService _inventoryService;
        private readonly IMealTypeService _mealTypeServicxe;
        public RateDetailController(IHotelService hotelService, IHotelRateService hotelRateService, IInventoryService inventoryService, IMealTypeService mealTypeService)
        {
            _hotelService = hotelService;
            _hotelRateService = hotelRateService;
            _inventoryService = inventoryService;
            _mealTypeServicxe = mealTypeService;
        }

        [HasPermission(DefaultActions.Update, DefaultResource.HotelRate)]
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

        [HasPermission(DefaultActions.View, DefaultResource.HotelRate)]
        public async Task<IActionResult> GetDetails(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            var data = await _hotelRateService.GetDetail(ratePlanId);
            data.RateList = await _inventoryService.GetListForRate(hotelId, ratePlanId, RoomTypeId);
            data.MealTypeList = await _mealTypeServicxe.MealDropdown();
            data.ChildAgeList = await _hotelRateService.ChildAgeDropdown(hotelId);
            return PartialView("_partialHotelRateAddUpdate", data);
        }

        [HasPermission(DefaultActions.Create, DefaultResource.HotelRate)]
        public async Task<IActionResult> AddRates(RatePlanUpdateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data inserted" };
            model.RateList = model.RateList.Where(x => x.Amount > 0).ToList();
            if (model.RateList.Any())
                response = await _hotelRateService.UpdateRate(model);
            return Json(response);
        }

        public async Task<IActionResult> GetRateDetailRange(RatesDetailSearchModel model)
        {
            var data = new List<CalendarDetailsModel>();
            try
            {
                data = (await _hotelRateService.GetList(model)).Data.Select(x => new CalendarDetailsModel()
                {
                    End = x.Date,
                    Title = x.HotelBeddingName,
                    Start = x.Date,
                    Id = x.Id,
                    extendedProps = x
                }).ToList();
                return Json(data);
            }
            catch (Exception)
            {
                return Json(data);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetUpdateRatesView(RatesDetailModel model)
        {
            return PartialView("_partialUpdateRateDetail", model);
        }

        [HttpPut]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelRate)]
        public async Task<IActionResult> UpdateRates(RatesDetailModel model)
        {
            var response = await _hotelRateService.UpdateRateDetail(model);
            return Json(model);
        }

        public async Task<IActionResult> GetChargeablesList(Guid RatePlanId)
        {
            var data = await _hotelRateService.GetChargeables(RatePlanId);
            return PartialView("_partialChargeablesList", data.Data);
        }
        [HasPermission(DefaultActions.Update, DefaultResource.RateParameter)]
        public async Task<IActionResult> AddUpdateChargeables(Guid RatePlanId, Guid? Id)
        {
            ChargeablesAddUpdateModel model = new();
            if (Id.HasValue)
                model = (await _hotelRateService.GetChargeableDetail(Id.Value)).Data;
            if (model.IsChild == true)
                model.ChargeFor = (int)ChargeFor.Child;
            model.RatePlanId = RatePlanId;
            return PartialView("_partialCreateChargeables", model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.RateParameter)]
        public async Task<IActionResult> AddUpdateChargeables(ChargeablesAddUpdateModel model)
        {
            if (model.ChargeFor == (int)ChargeFor.Child)
                model.IsChild = true;
            var data = await _hotelRateService.AddUpdateChargeable(model);
            return Json(data);
        }

        public async Task<IActionResult> DeleteChargeables(Guid Id)
        {
            var data = await _hotelRateService.DeleteChargeables(Id);
            return Json(data);
        }


        #region Mealplan Congig
        [HasPermission(DefaultActions.Update, DefaultResource.RateParameter)]

        public async Task<IActionResult> AddMealType(UpdateMealPlanModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data inserted" };
            List<Guid> BeddingRoomTypeMatrixIds = JsonConvert.DeserializeObject<List<Guid>>(model.BeddingRoomTypeMatrixIdList);
            model.MealPlan.ForEach(m => m.BeddingRoomTypeMatrixIds = BeddingRoomTypeMatrixIds);
            if (BeddingRoomTypeMatrixIds != null && BeddingRoomTypeMatrixIds.Any())
                response = await _hotelRateService.AddMealType(model);
            return Json(response);
        }

        public async Task<IActionResult> RefreshMealPlan(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            MealPlanDetailModel model = new MealPlanDetailModel();
            model.RateList = await _inventoryService.GetListForRate(hotelId, ratePlanId, RoomTypeId);
            model.MealTypeList = await _mealTypeServicxe.MealDropdown();
            model.ChildList = await _hotelRateService.ChildAgeDropdown(hotelId);
            model.RatePlanId = ratePlanId;
            return PartialView("_partialCreateMealConfig", model);
        }
        #endregion

        #region ExtraBed
        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.RateParameter)]
        public async Task<IActionResult> ConfigureExtraBed(UpdateExtraBedModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data inserted" };
            List<Guid> BeddingRoomTypeMatrixIds = JsonConvert.DeserializeObject<List<Guid>>(model.BeddingRoomTypeMatrixIdList);
            if (model.EBConfig.Any() && model.EBConfig != null)
            {
                List<RateEBConfigModel> data = new List<RateEBConfigModel>();
                foreach (var item in model.EBConfig)
                {
                    //if (!item.IsIncluded)
                    //    continue;

                    RateEBConfigModel config = new RateEBConfigModel()
                    {
                        IsIncluded = item.IsIncluded,
                        Charge = model.EBConfig?.FirstOrDefault()?.Charge,
                        Markup = model.EBConfig?.FirstOrDefault()?.Markup,
                        IsMarkupPercentage = model.EBConfig?.FirstOrDefault()?.IsMarkupPercentage ?? false,
                        MealTypeId = item.MealTypeId,
                        ChildExtraBedConfig = model.EBConfig?.FirstOrDefault()?.ChildExtraBedConfig
                    };
                    data.Add(config);
                }
                model.EBConfig = data;
            }
            model.EBConfig.ForEach(m => m.BeddingRoomTypeMatrixIds = BeddingRoomTypeMatrixIds);
            if (BeddingRoomTypeMatrixIds != null && BeddingRoomTypeMatrixIds.Any())
                response = await _hotelRateService.AddExtraBed(model);
            return Json(response);
        }

        public async Task<IActionResult> RefreshExtraBedFrom(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            ExtraBedDetailModel model = new ExtraBedDetailModel();
            model.RateList = await _inventoryService.GetListForRate(hotelId, ratePlanId, RoomTypeId);
            model.MealTypeList = await _mealTypeServicxe.MealDropdown();
            model.ChildList = await _hotelRateService.ChildAgeDropdown(hotelId);
            model.RatePlanId = ratePlanId;
            return PartialView("_partialCreateExtraBedConfig", model);
        }

        #endregion
        [HttpPost]
        public async Task<IActionResult> ViewDetails(RatesDetailModel model)
        {
            return PartialView("_partialRateViewDetails", model);
        }
    }
}
