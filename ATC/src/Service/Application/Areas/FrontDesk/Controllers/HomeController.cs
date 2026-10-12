using Application.Areas.FrontDesk.Controllers.Common;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.SelfBooking;
using Application.ServiceExtension;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.FrontDesk.Controllers;
public class HomeController : FrontDeskBaseController
{
    private readonly ISelfBookingService _bookingService;

    public HomeController(ISelfBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index()
    {
        var hotelList = User.HotelList();
        BasicHotelSearchModel searchModal = new();
        searchModal.HotelId = Guid.Parse(hotelList.FirstOrDefault());
        var modal = await _bookingService.GetDetail(searchModal);
        return View(modal);
    }

    [HttpPost]
    public async Task<IActionResult> Index(BasicHotelSearchModel data)
    {
        var modal = await _bookingService.GetDetail(data);
        return PartialView("_partialBookingAvailable", modal);
    }

    [HttpPost]
    public IActionResult GetTotal(SelfBookingCheckoutModel model)
    {
        return PartialView("_partialSelfBookingTotal", model);
    }

    [HttpPost]
    public IActionResult BookNow(SelfBookingCheckoutModel model)
    {
        return View(model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> CompleteBooking(SelfBookingCheckoutModel model)
    {
        var response = await _bookingService.CreateBooking(model);
        return Json(response);
    }
}
