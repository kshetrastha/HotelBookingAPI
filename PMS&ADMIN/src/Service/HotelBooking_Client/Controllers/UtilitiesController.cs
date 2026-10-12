using HotelBooking_Client.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers
{
    public class UtilitiesController : BaseController
    {
        private readonly IUtilitiesService _utilitiesService;

        public UtilitiesController(IUtilitiesService utilitiesService)
        {
            _utilitiesService = utilitiesService;
        }

        public async Task<IActionResult> AvailableLocation(string? searchText)
        {
            var data = await _utilitiesService.GetAvailableLocations(searchText);
            //data.Add(new Models.Utilities.AvailableLocationDto
            //{
            //    CityName = "Singapore ",
            //    Name = "Singapore City"
                
            //});
            return Json(data);
        }

        public async Task<IActionResult> FromPlace(string? keyword)
        {
            var data = await _utilitiesService.FromPlaceDropdown(keyword);
            return Json(data);
        }

        public async Task<IActionResult> ToPlace(Guid from, string? keyword)
        {
            var data = await _utilitiesService.ToPlaceDropdown(from, keyword);
            return Json(data);
        }

      
    }
}
