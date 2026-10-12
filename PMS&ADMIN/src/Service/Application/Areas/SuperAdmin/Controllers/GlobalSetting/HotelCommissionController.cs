using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.SuperAdmin.GlobalSetting.HotelCommission;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    public class HotelCommissionController : SuperAdminBaseController
    {
        private readonly IHotelCommissionService _settingService;

        public HotelCommissionController(IHotelCommissionService settingService)
        {
            _settingService = settingService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _settingService.GetAll(string.Empty);
            return View(data);
        }

        public async Task<IActionResult> Search(string? Keyword)
        {
            var model = await _settingService.GetAll(Keyword);
            return PartialView("_partialHotelCommissionList", model);
        }

        public async Task<IActionResult> Create(HotelCommissionModel model)
        {
            var data = await _settingService.Create(model);
            return Json(data);
        }
    }
}
