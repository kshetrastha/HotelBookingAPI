using HotelBooking_Client.Interface.DynamicPage;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly IDynamicPageService _dynamicPageService;

        public DashboardController(IDynamicPageService dynamicPageService)
        {
            _dynamicPageService = dynamicPageService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [Route("Dashboard/{settingType}")]
        public async Task<IActionResult> DynamicPage(Enum.DynamicPage settingType)
        {
            var data = await _dynamicPageService.Detail(settingType);
            return View(data.Data);
        }
    }
}
