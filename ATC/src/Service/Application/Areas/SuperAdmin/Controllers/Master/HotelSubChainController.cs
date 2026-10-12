using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.HotelSubChain;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class HotelSubChainController : SuperAdminBaseController
    {
        private readonly IHotelSubChainService _hotelSubChainService;

        public HotelSubChainController(IHotelSubChainService hotelSubChainService)
        {
            _hotelSubChainService = hotelSubChainService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _hotelSubChainService.GetAll(new HotelSubChainPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(HotelSubChainPaginationModel model)
        {
            var data = await _hotelSubChainService.GetAll(model);
            return PartialView("_partialHotelSubChainList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateHotelSubChain", new HotelSubChainCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(HotelSubChainCreateModel model)
        {
            var response = await _hotelSubChainService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _hotelSubChainService.GetById(Id);
            return PartialView("_partialUpdateHotelSubChain", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(HotelSubChainUpdateModel model)
        {
            var response = await _hotelSubChainService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _hotelSubChainService.Delete(Id);
            return Json(data);
        }
    }
}
