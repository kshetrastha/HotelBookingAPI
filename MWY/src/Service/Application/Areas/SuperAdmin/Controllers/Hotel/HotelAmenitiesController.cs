using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Hotel.HotelAmenities;
using Application.Models.SuperAdmin.Hotel.HotelFacilities;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class HotelAmenitiesController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelAmenitiesService _hotelAmenitiesService;
        private readonly IMapper _mapper;

        public HotelAmenitiesController(IHotelAmenitiesService hotelAmenitiesService, IHotelService hotelService, IMapper mapper)
        {
            _hotelService = hotelService;
            _hotelAmenitiesService = hotelAmenitiesService;
            _mapper = mapper;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View,DefaultResource.Hotel)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelAmenitiesModal modal = new();
            var data = await _hotelService.GetName(hotelId);
            modal.HotelName = data.HotelName;
            modal.HotelId = data.HotelId;
            modal.Amenities = new HotelAmenitiesCreateListModel()
            {
                AmenitiesList = _mapper.Map<List<HotelAmenitiesCreateModel>>(await _hotelAmenitiesService.Get(hotelId))
            };
            return View(modal);
        }

        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Get(Guid hotelId)
        {
            var data = _mapper.Map<List<HotelAmenitiesCreateModel>>(await _hotelAmenitiesService.Get(hotelId));
            return View("_partialHotelAmenities", new HotelAmenitiesCreateListModel() { AmenitiesList = data });
        }

        [HasPermission(DefaultActions.Update, DefaultResource.Hotel)]
        [HttpPost, FormValidator]
        public async Task<IActionResult> SaveAmenities(HotelAmenitiesCreateListModel model)
        {
            var data = await _hotelAmenitiesService.AddOrUpdate(model);
            return Json(data);
        }
    }
}
