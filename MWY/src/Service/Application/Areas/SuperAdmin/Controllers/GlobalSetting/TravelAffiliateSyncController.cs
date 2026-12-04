using Application.Interface.Region;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.SuperAdmin.GlobalSetting.TravelAffiliateSync;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    /// <summary>Travel Affiliate (Travel Prologue) hotel sync: start a sync, see every run and every record each run touched.</summary>
    [Area("SuperAdmin")]
    [Authorize]
    public class TravelAffiliateSyncController : Controller
    {
        private readonly ITravelAffiliateSyncService _syncService;
        private readonly IRegionService _regionService;

        public TravelAffiliateSyncController(ITravelAffiliateSyncService syncService, IRegionService regionService)
        {
            _syncService = syncService;
            _regionService = regionService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new TravelAffiliateSyncIndexModel
            {
                Countries = await _regionService.GetCountriesDropdown(string.Empty, null),
                Runs = await _syncService.GetRuns(new TravelAffiliateSyncRunFilter())
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Runs(TravelAffiliateSyncRunFilter filter)
        {
            return PartialView("_partialRunList", await _syncService.GetRuns(filter));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(StartTravelAffiliateSyncModel model)
        {
            if (model.Scope == "Country" && (model.CountryIds == null || model.CountryIds.Count == 0))
            {
                return Json(new Models.Common.ResponseModel<Guid> { Succeeded = false, Message = "Select at least one country." });
            }
            return Json(await _syncService.Start(model));
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var data = await _syncService.GetRun(id);
            if (data?.Succeeded != true || data.Data == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(data.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Items(TravelAffiliateSyncItemFilter filter)
        {
            return PartialView("_partialItemList", new TravelAffiliateSyncItemsViewModel
            {
                Filter = filter,
                Page = await _syncService.GetItems(filter)
            });
        }
    }
}
