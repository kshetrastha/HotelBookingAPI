using Application.Interface.SuperAdmin.Tenants;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;
using Application.Models.SuperAdmin.Tenant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Tenant
{
    // Web/Areas/SuperAdmin/Controllers/TenantController.cs
    [Area("SuperAdmin")]
    [Authorize]
    public class TenantController : Controller
    {
        private readonly ITenantService _tenantService;

        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new TenantsModel();
            var data = await _tenantService.GetAllAsync();
            model.DataList = data;
            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var model = new TenantDto();
            return View(model);
        }

        public async Task<IActionResult> Update(Guid Id)
        {
            var model = await _tenantService.GetById(Id);
            return View("Create", model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TenantDto model)
        {
            var data = await _tenantService.CreateUpdate(model);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(ToggleStatusModel model)
        {
            var resp = await _tenantService.ChangeStatus(model);
            return Json(resp);
        }
    }
}
