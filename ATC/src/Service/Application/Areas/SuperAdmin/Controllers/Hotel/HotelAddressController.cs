using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.Region;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelAddress;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class HotelAddressController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelAddressService _hotelAddressService;
        private readonly IRegionService _regionService;
        private readonly IMapper _mapper;

        public HotelAddressController(IHotelAddressService hotelAddressService, IRegionService regionService, IHotelService hotelService, IMapper mapper)
        {
            _hotelService = hotelService;
            _hotelAddressService = hotelAddressService;
            _regionService = regionService;
            _mapper = mapper;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelAddressModal modal = new();
            var data = await _hotelService.GetName(hotelId);
            modal.HotelId = data.HotelId;
            modal.HotelName = data.HotelName;
            modal.Address = await GetAddress(hotelId);
            return View(modal);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Get(Guid hotelId)
        {
            var data = await GetAddress(hotelId);
            return View("_partialHotelAddress", data);
        }

        public async Task<HotelAddressCreateModel> GetAddress(Guid hotelId)
        {
            var data = _mapper.Map<HotelAddressCreateModel>(await _hotelAddressService.Get(hotelId));
            data.HotelDetailsId = hotelId;
            data.CountryList = await _regionService.GetCountriesDropdown(string.Empty, data.CountryId);
            if (data.StateId > 0 && data.CountryId > 0)
                data.StateList = await _regionService.GetStateDropdown(data.CountryId, string.Empty, data.StateId);
            return data;
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.Hotel)]
        public async Task<IActionResult> SaveAddress(HotelAddressCreateModel model)
        {
            ResponseModel<string> data;
            if (model.Id == new Guid())
                data = await _hotelAddressService.Create(_mapper.Map<HotelAddressAPICreateModel>(model));
            else
                data = await _hotelAddressService.Update(_mapper.Map<HotelAddressAPIUpdateModel>(model));
            return Json(data);
        }
    }
}
