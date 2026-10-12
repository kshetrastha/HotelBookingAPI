using HotelBooking_Client.Interface;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.Models.PrologueAPI;
using HotelBooking_Client.Repository;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HotelBooking_Client.Controllers
{
    [AllowAnonymous]
    public class TravelPrologueController : Controller
    {
        private readonly IPrologueAPIService _prologueAPIService;

        public TravelPrologueController(IPrologueAPIService prologueAPIService)
        {
            _prologueAPIService = prologueAPIService;
        }
        public async Task<IActionResult> SearchHotel(PTHotelSearchModel model)
        {
            var data = await _prologueAPIService.GetHotelLists(model);
            if (data?.Hotels?.Count() > 0)
                model.DataList = data.Hotels.ToList() ?? new();
            model.Adult = model.PAX.Select(a => a.Adult).Sum();
            model.Child = model.PAX.Select(a => a.Child).Sum();
            model.Room = model.PAX.Count();
            if (model.TotalRow == 0)
                model.TotalRow = model?.DataList?.Count??0;
            return View(model);
        }
        public async Task<IActionResult> GetCities(string countryCode)
        {
            var data = await _prologueAPIService.GetCitiesAsync(countryCode);
            return Json(data);

        }
        public async Task<IActionResult> Detail(TPHotelDetailModel model)
        {            
            var data = await _prologueAPIService.GetHotelDetails(model);
            return View(data??new());
        }
    }
}
