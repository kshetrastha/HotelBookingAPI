using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Hotel.PopularLandmark;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class PopularLandmarkController : SuperAdminBaseController
    {
        private readonly IPopularLandmarkService _landmarkService;
        private readonly IHotelService _hotelService;
        private readonly IMapper _mapper;

        public PopularLandmarkController(IPopularLandmarkService landmarkService, IHotelService hotelService, IMapper mapper)
        {
            _landmarkService = landmarkService;
            _hotelService = hotelService;
            _mapper = mapper;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelNameLandmarkModel model = new();
            var data = await _hotelService.GetName(hotelId);
            model.HotelName = data.HotelName;
            model.HotelId = data.HotelId;
            model.DataList = await _landmarkService.GetList(hotelId);
            return View(model);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> GetList(Guid hotelId)
        {
            var model = await _landmarkService.GetList(hotelId);
            return View("_partialPopularLandmarkList", model);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> AddUpdateModel(PopularLandmarkDto? model)
        {
            return View("_partialAddUpdateLandmark", model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Create, DefaultResource.PopularLandmark)]
        public async Task<IActionResult> AddUpdate(PopularLandmarkDto? model)
        {
            if (model.Id == Guid.Empty)
                return Json(await _landmarkService.Add(model));
            return Json(await _landmarkService.Update(model));
        }

    }
}
