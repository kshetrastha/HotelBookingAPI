using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Interface.SuperAdmin.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers
{
    public class DashboardController : SuperAdminBaseController
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [UserAccess]
        public async Task<IActionResult> Index()
        {
            var model = await _dashboardService.GetDashboardData();
            return View(model);
        }
    }
}
