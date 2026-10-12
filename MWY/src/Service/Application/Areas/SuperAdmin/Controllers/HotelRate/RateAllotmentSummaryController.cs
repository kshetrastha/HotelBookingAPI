using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.RateAllotmentSummary;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class RateAllotmentSummaryController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelRateService _hotelRateService;
        private readonly IMapper _mapper;
        private readonly IRateAllotmentSummaryService _rateAllotmentSummaryService;

        public RateAllotmentSummaryController(IHotelService hotelService,
            IHotelRateService hotelRateService, IMapper mapper, IRateAllotmentSummaryService rateAllotmentSummaryService)
        {
            _hotelService = hotelService;
            _hotelRateService = hotelRateService;
            _mapper = mapper;
            _rateAllotmentSummaryService = rateAllotmentSummaryService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.Summary)]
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

        public async Task<IActionResult> GetRateAllotmentSummary(RatesDetailSearchModel model)
        {
            var data = new List<CalendarDetailsModel>();
            try
            {
                data = (await _rateAllotmentSummaryService.GetList(model)).Data.Select(x => new CalendarDetailsModel()
                {
                    End = x.Date,
                    Title = x.HotelBeddingName,
                    Start = x.Date,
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
        [HasPermission(DefaultActions.View, DefaultResource.Summary)]
        public async Task<IActionResult> ViewSummary(RateAllotmentSummaryModel model)
        {
            return PartialView("_partialRateAndAllotmentSummary", model);
        }
    }
}
