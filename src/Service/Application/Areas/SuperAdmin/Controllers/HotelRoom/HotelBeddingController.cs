using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.HotelRoom
{
    public class HotelBeddingController : SuperAdminBaseController
    {
        private readonly IHotelBeddingService _hotelBeddingService;
        private readonly IMapper _mapper;

        public HotelBeddingController(IHotelBeddingService hotelBeddingService, IMapper mapper)
        {
            _hotelBeddingService = hotelBeddingService;
            _mapper = mapper;
        }

        public async Task<IActionResult> GetList(Guid hotelRoomTypeId, Guid hotelId)
        {
            var data = _mapper.Map<List<HotelBeddingCreateModel>>(await _hotelBeddingService.Get(hotelRoomTypeId, hotelId));
            return View("_partialHotelBedding", new HotelBeddingCreateListModel() { BeddingList = data });
        }

        //[HttpPost, FormValidator]
        //public async Task<IActionResult> Update(HotelBeddingCreateListModel model)
        //{
        //    var data = await _hotelBeddingService.AddOrUpdate(model);
        //    return Json(data);
        //}
    }
}
