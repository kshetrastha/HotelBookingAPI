using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.SuperAdmin.HotelRate.MarketRestriction;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class MarketRestrictionController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IMarketRestrictionService _marketRestrictionService;
        private readonly IMapper _mapper;

        public MarketRestrictionController(IHotelService hotelService, IMarketRestrictionService marketRestrictionService, IMapper mapper)
        {
            _hotelService = hotelService;
            _marketRestrictionService = marketRestrictionService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(Guid hotelId, Guid ratePlanId)
        {
            MarketRestrictionModel data = new();
            var hotelDetail = await _hotelService.GetName(hotelId);
            data.HotelId = hotelDetail.HotelId;
            data.HotelName = hotelDetail.HotelName;
            data.RatePlanId = ratePlanId;
            data.DataList = await _marketRestrictionService.GetList(ratePlanId);
            return View(data);
        }
        [HasPermission(DefaultActions.Update, DefaultResource.RateMarketRestriction)]
        public async Task<IActionResult> Update(MarketRestrictionModel model)
        {
            var response = await _marketRestrictionService.Update(model);
            return Json(response);
        }
    }
}
