using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.DynamicPage;
using Application.Models.SuperAdmin.DynamiPage;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.DynamicPage
{
    public class DynamicPageController : SuperAdminBaseController
    {
        private readonly IDynamicPageService _dynamicPageService;

        public DynamicPageController(IDynamicPageService dynamicPageService)
        {
            _dynamicPageService = dynamicPageService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.DynamicPage)]
        public async Task<IActionResult> Index()
        {
            var data = await _dynamicPageService.GetAll();
            return View(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Update(Application.Enum.DynamicPage settingType)
        {
            var data = await _dynamicPageService.Detail(settingType);
            return View(data.Data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Update(DynamicPageDto model)
        {
            var data = await _dynamicPageService.Update(model);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.TourGuide)]
        public async Task<IActionResult> Detail(Application.Enum.DynamicPage settingType)
        {
            var data = await _dynamicPageService.Detail(settingType);
            return View(data.Data);
        }
    }
}
