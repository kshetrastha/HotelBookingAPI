using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class HotelRoomFacilitiesController : SuperAdminBaseController
    {
        private readonly IHotelRoomFacilitiesService _hotelRoomFacilitiesService;
        private readonly IMapper _mapper;

        public HotelRoomFacilitiesController(IHotelRoomFacilitiesService hotelRoomFacilitiesService, IMapper mapper)
        {
            _hotelRoomFacilitiesService = hotelRoomFacilitiesService;
            _mapper = mapper;
        }
        public async Task<IActionResult> GetList(Guid hotelRoomTypeId)
        {
            var data = _mapper.Map<List<HotelRoomFacilitiesCreateModel>>(await _hotelRoomFacilitiesService.Get(hotelRoomTypeId));
            return View("_partialHotelRoomFacilities", new HotelRoomFacilitiesCreateListModel() { FacilitiesList = data });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Update(HotelRoomFacilitiesCreateListModel model)
        {
            var data = await _hotelRoomFacilitiesService.AddOrUpdate(model);
            return Json(data);
        }
    }
}
