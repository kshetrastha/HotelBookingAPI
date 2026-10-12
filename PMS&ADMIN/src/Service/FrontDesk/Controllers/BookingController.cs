using FrontDesk.Interface.Booking;
using FrontDesk.Interface.Tebabt;
using FrontDesk.Models.Booking;
using FrontDesk.ServiceExtension;
using Microsoft.AspNetCore.Mvc;

namespace FrontDesk.Controllers;
public class BookingController : Controller
{
    private readonly IBookingService _transactionService;
    private readonly ITenantService _tenantService;

    public BookingController(IBookingService transactionService, ITenantService tenantService)
    {
        _transactionService = transactionService;
        _tenantService = tenantService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HotelTransactionPaginationModel();
        model.HotelId = Guid.Parse(User.HotelList().FirstOrDefault());
        model = await _transactionService.GetAll(model);
        model.TenantList  = await _tenantService.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Index(HotelTransactionPaginationModel data)
    {
        data = await _transactionService.GetAll(data);
        return PartialView("_partialBookingList", data);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string Id)
    {
        var data = await _transactionService.Detail(Id);
        return View(data);
    }
}
