using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Hotel.HotelFacilities;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class HotelFacilitiesController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelFacilitiesService _hotelFacilitiesService;
        private readonly IMapper _mapper;

        public HotelFacilitiesController(IHotelFacilitiesService hotelFacilitiesService, IHotelService hotelService, IMapper mapper)
        {
            _hotelService = hotelService;
            _hotelFacilitiesService = hotelFacilitiesService;
            _mapper = mapper;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelFacilitiesModal modal = new();
            var data = await _hotelService.GetName(hotelId);
            modal.HotelName = data.HotelName;
            modal.HotelId = data.HotelId;
            modal.Facilities = new HotelFacilitiesCreateListModel()
            {
                FacilitiesList = _mapper.Map<List<HotelFacilitiesCreateModel>>(await _hotelFacilitiesService.Get(hotelId))
            };
            return View(modal);
        }

        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Get(Guid hotelId)
        {
            var data = _mapper.Map<List<HotelFacilitiesCreateModel>>(await _hotelFacilitiesService.Get(hotelId));
            return View("_partialHotelFacilities", new HotelFacilitiesCreateListModel() { FacilitiesList = data });
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.Hotel)]
        public async Task<IActionResult> SaveFacilities(HotelFacilitiesCreateListModel model)
        {
            var data = await _hotelFacilitiesService.AddOrUpdate(model);
            return Json(data);
        }
    }
}
