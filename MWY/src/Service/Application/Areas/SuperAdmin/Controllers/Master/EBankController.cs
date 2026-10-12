using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.EBank;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class EBankController : SuperAdminBaseController
    {
        private readonly IEBankService _eBankService;
        private readonly IHotelUtilitiesService _hotelUtilities;

        public EBankController(IEBankService eBankService, IHotelUtilitiesService hotelUtilities)
        {
            _eBankService = eBankService;
            _hotelUtilities = hotelUtilities;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _eBankService.GetAll(new EBankPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(EBankPaginationModel model)
        {
            var data = await _eBankService.GetAll(model);
            return PartialView("_partialEBankList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateEBank", new EBankCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(EBankCreateModel model)
        {
            var response = await _eBankService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _eBankService.GetDetail(Id);
            return PartialView("_partialUpdateEBank", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(EBankUpdateModel model)
        {
            var response = await _eBankService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _eBankService.Delete(Id);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> EBankDropdown(string? Keyword)
        {
            var data = await _hotelUtilities.GetEBankDropdown(Keyword);
            return Json(data);
        }
    }
}
