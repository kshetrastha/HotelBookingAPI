using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.SuperAdmin.GlobalSetting.GlobalConfig;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    public class GlobalSettingController : SuperAdminBaseController
    {
        private readonly IGlobalSettingService _settingService;

        public GlobalSettingController(IGlobalSettingService settingService)
        {
            _settingService = settingService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _settingService.GetAll();
            return View(data);
        }

        public async Task<IActionResult> Create(GlobalSettingDto model)
        {
            var data = await _settingService.Create(model);
            return Json(data);
        }
    }
}
