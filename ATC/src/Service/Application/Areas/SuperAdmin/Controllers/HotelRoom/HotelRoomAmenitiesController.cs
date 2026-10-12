using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class HotelRoomAmenitiesController : SuperAdminBaseController
    {
        private readonly IHotelRoomAmenitiesService _hotelRoomAmenitiesService;
        private readonly IMapper _mapper;

        public HotelRoomAmenitiesController(IHotelRoomAmenitiesService hotelRoomAmenitiesService, IMapper mapper)
        {
            _hotelRoomAmenitiesService = hotelRoomAmenitiesService;
            _mapper = mapper;
        }
        public async Task<IActionResult> GetList(Guid hotelRoomTypeId)
        {
            var data = _mapper.Map<List<HotelRoomAmenitiesCreateModel>>(await _hotelRoomAmenitiesService.Get(hotelRoomTypeId));
            return View("_partialHotelRoomAmenities", new HotelRoomAmenitiesCreateListModel() { AmenitiesList = data });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Update(HotelRoomAmenitiesCreateListModel model)
        {
            var data = await _hotelRoomAmenitiesService.AddOrUpdate(model);
            return Json(data);
        }
    }
}
