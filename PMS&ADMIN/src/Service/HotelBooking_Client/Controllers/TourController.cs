using HotelBooking_Client.Interface.Tour;
using HotelBooking_Client.Models.Tour;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace HotelBooking_Client.Controllers
{
    public class TourController : BaseController
    {
        private readonly ITourService _tourService;

        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public async Task<IActionResult> Index()
        {
            TourListPaginationModel model = new();
            model.PaginationSetting.PageSize = 9;
            model = await _tourService.GetAll(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(int PageNum,string searchKey)
        {
            TourListPaginationModel data = new();
            data.PaginationSetting.PageNum = PageNum;
            data.PaginationSetting.PageSize = 9;
            data.Keyword = searchKey;
            data = await _tourService.GetAll(data);
            return PartialView("_partialTourDataList", data);
        }

        public async Task<IActionResult> ViewContent(Guid Id)
        {
            var model = await _tourService.GetDetail(Id);
            return View(model);
        }

        public async Task<IActionResult> ContentDetail(Guid Id)
        {
            var model = await _tourService.GetContent(Id);
            return Content(model, "text/html");
        } 
    }
}
