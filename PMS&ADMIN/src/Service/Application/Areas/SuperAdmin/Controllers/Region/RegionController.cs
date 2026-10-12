using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.Region;
using Application.Models.SuperAdmin.Region.City;
using Application.Models.SuperAdmin.Region.Country;
using Application.Models.SuperAdmin.Region.State;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Region
{
    public class RegionController : SuperAdminBaseController
    {
        private readonly IRegionService _regionService;

        public RegionController(IRegionService regionService)
        {
            _regionService = regionService;
        }
        
        #region Country
        public async Task<IActionResult> Country()
        {
            var data = await _regionService.GetCountryPaginated(new CountryPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> CountryAsync(CountryPaginationModel model)
        {
            var data = await _regionService.GetCountryPaginated(model);
            return PartialView("_partialCountryList", data);
        }

        [HttpGet]
        public async Task<IActionResult> EditCountry(CountryDetailModel? model)
        {
            if (model is null)
                model = new();
            return View("_partialAddUpdateCountry", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCountry(CountryDetailModel model)
        {
            var data = await _regionService.SaveCountry(model);
            return Json(data);
        }


        public async Task<IActionResult> TPCountry()
        {
            var data = await _regionService.GetCountryPaginated(new CountryPaginationModel() { GetOnlyTravelAffiliate = true});
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> TPCountryAsync(CountryPaginationModel model)
        {
            model.GetOnlyTravelAffiliate = true;
            var data = await _regionService.GetCountryPaginated(model);
            return PartialView("_partialTPCountryList", data);
        }

        public async Task<IActionResult> EnableCountry()
        {
            var model = new CountryTpChangeViewModel()
            {
                Country = await _regionService.GetCountriesDropdown(string.Empty, null)
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EnableCountryForTp(CountryTpChangeModel model)
        {
            var data = await _regionService.EnableCountryForTp(model);
            return Json(data);
        }
        #endregion

        #region State
        public async Task<IActionResult> State()
        {
            var data = await _regionService.GetStatePaginated(new StatePaginationModel());
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> StateAsync(StatePaginationModel model)
        {
            var data = await _regionService.GetStatePaginated(model);
            return PartialView("_partialStateList", data);
        }

        [HttpGet]
        public async Task<IActionResult> EditState(StateDetailModel? model)
        {
            if (model is null)
                model = new();
            return View("_partialAddUpdateState", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveState(StateDetailModel model)
        {
            var data = await _regionService.SaveState(model);
            return Json(data);
        }
        #endregion

        #region City
        public async Task<IActionResult> City()
        {
            var data = await _regionService.GetCityPaginated(new CityPaginationModel());
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> CityAsync(CityPaginationModel model)
        {
            var data = await _regionService.GetCityPaginated(model);
            return PartialView("_partialCityList", data);
        }
        [HttpGet]
        public async Task<IActionResult> EditCity(CityDetailModel? model)
        {
            if (model is null)
                model = new();
            return View("_partialAddUpdateCity", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCity(CityDetailModel model)
        {
            var data = await _regionService.SaveCity(model);
            return Json(data);
        }
        #endregion
    }
}
