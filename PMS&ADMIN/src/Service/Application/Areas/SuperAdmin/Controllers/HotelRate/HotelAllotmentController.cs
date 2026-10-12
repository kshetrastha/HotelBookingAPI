using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Allotment;
using Application.Models.SuperAdmin.HotelRate.Chargeables;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class HotelAllotmentController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IInventoryService _inventoryService;
        private readonly IHotelRatePlanAllotmentService _ratePlanAllotmentservice;
        private readonly IHotelRateService _hotelRateService;
        private readonly IMapper _mapper;

        public HotelAllotmentController(IHotelService hotelService, IInventoryService inventoryService, IHotelRatePlanAllotmentService hotelRatePlanAllotmentService, IHotelRateService hotelRateService, IMapper mapper)
        {
            _hotelService = hotelService;
            _inventoryService = inventoryService;
            _ratePlanAllotmentservice = hotelRatePlanAllotmentService;
            _hotelRateService = hotelRateService;
            _mapper = mapper;
        }
        [HasPermission(DefaultActions.View, DefaultResource.RateAllotment)]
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
        [HasPermission(DefaultActions.Create, DefaultResource.RateAllotment)]

        public async Task<IActionResult> AddAllotment(RatPlaneAllotmentUpdateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data inserted" };
            if (model.AllotmentList != null)
                model.AllotmentList = model.AllotmentList.Where(x => x.Allotments > 0).ToList();
            if (model.AllotmentList != null && model.AllotmentList.Any())
                response = await _ratePlanAllotmentservice.UpdateRateAllotment(model);
            return Json(response);
        }

        public async Task<IActionResult> GetDetails(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            var data = await _hotelRateService.GetDetail(ratePlanId);
            data.AllotmentList = await _ratePlanAllotmentservice.GetListForAllotment(hotelId, ratePlanId, RoomTypeId);
            var allotmentData = new RatePlaneAllotmentDetail()
            {
                Id = data.Id,
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                AllotmentList = data.AllotmentList,
            };
            return PartialView("_partialHotelAllotmentAddUpdate", allotmentData);
        }

        public async Task<IActionResult> GetAllotmentDetailRange(RatesDetailSearchModel model)
        {
            var data = new List<CalendarDetailsModel>();
            try
            {
                data = (await _ratePlanAllotmentservice.GetList(model)).Data.Select(x => new CalendarDetailsModel()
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

        public async Task<IActionResult> GetUpdateAllotmentView(AllotmentDetailModel model)
        {
            return PartialView("_partialUpdateAllotmentDetail", model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.RateAllotment)]

        public async Task<IActionResult> UpdateAllotment(AllotmentDetailModel model)
        {
            var data = await _ratePlanAllotmentservice.UpdateAllotment(model);
            return Json(data);
        }
        [HasPermission(DefaultActions.Create, DefaultResource.RateAllotment)]
        public async Task<IActionResult> AddUpdateChargeables(Guid RatePlanId, Guid? Id)
        {
            ChargeablesAddUpdateModel model = new();
            if (Id.HasValue)
                model = (await _hotelRateService.GetChargeableDetail(Id.Value)).Data;
            model.RatePlanId = RatePlanId;
            return PartialView("_partialCreateChargeables", model);
        }

        [HasPermission(DefaultActions.Delete, DefaultResource.RateAllotment)]
        public async Task<IActionResult> DeleteChargeables(Guid Id)
        {
            var data = await _hotelRateService.DeleteChargeables(Id);
            return Json(data);
        }
    }
}
