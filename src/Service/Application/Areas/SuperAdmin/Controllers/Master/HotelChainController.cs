using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.HotelChain;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class HotelChainController : SuperAdminBaseController
    {
        private readonly IHotelChainService _hotelChainService;

        public HotelChainController(IHotelChainService hotelChainService)
        {
            _hotelChainService = hotelChainService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _hotelChainService.GetAll(new HotelChainPaginationModel());
            return View(data);
        }
        
        [HttpPost]
        public async Task<IActionResult> IndexAsync(HotelChainPaginationModel model)
        {
            var data = await _hotelChainService.GetAll(model);
            return PartialView("_partialHotelChainList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateHotelChain", new HotelChainCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(HotelChainCreateModel model)
        {
            var response = await _hotelChainService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _hotelChainService.GetById(Id);
            return PartialView("_partialUpdateHotelChain", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(HotelChainUpdateModel model)
        {
            var response = await _hotelChainService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _hotelChainService.Delete(Id);
            return Json(data);
        }
    }
}
