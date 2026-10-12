using Application.Interface.Region;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
    [AllowAnonymous]
    public class RegionController : Controller
    {
        private readonly IRegionService _regionService;

        public RegionController(IRegionService regionService)
        {
            _regionService = regionService;
        }

        [HttpGet]
        public async Task<IActionResult> CountryDropdown(string? keyword)
        {
            var CountryList = await _regionService.GetCountriesDropdown(keyword, null);
            return Json(CountryList);
        }        
        
        [HttpGet]
        public async Task<IActionResult> StateDropdown(int countryId ,string? keyword)
        {
            var StateList = await _regionService.GetStateDropdown(countryId, keyword, null);
            return Json(StateList);
        }        
        
        [HttpGet]
        public async Task<IActionResult> CityDropdown(int? stateId, string? keyword)
        {
            var CityList = await _regionService.GetCityDropdown(stateId, keyword, null);
            return Json(CityList);
        }
        
        [HttpGet]
        public async Task<IActionResult> CityFromCountry(int countryId, string? keyword)
        {
            var CityList = await _regionService.GetCityFromCountry(countryId, keyword, null);
            return Json(CityList);
        }
    }
}
