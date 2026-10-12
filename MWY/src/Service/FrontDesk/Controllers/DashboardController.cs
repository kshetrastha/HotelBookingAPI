using FormHelper;
using FrontDesk.Interface.RoomSearch;
using FrontDesk.Models.Booking;
using FrontDesk.Models.Common;
using FrontDesk.Models.HotelSearch;
using FrontDesk.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FrontDesk.Controllers;

[Authorize]
public class DashboardController : BaseController
{
    private readonly IRoomSearchService _roomSearchService;

    public DashboardController(IRoomSearchService roomSearchService)
    {
        _roomSearchService = roomSearchService;
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<IActionResult> Calendar()
    {
        return View();
    }

    public async Task<IActionResult> AllotmentCalendar()
    {
        var hotelId = Guid.Parse(User.HotelList()?.FirstOrDefault());
        var data = await _roomSearchService.GetList(hotelId);
        return View(data);
    }

    public IActionResult Reservation()
    {
        var hotelId = User.HotelList().FirstOrDefault();
        HotelReservationModel model = new HotelReservationModel();
        model.HotelDetailsId = Guid.Parse(hotelId);
        return View(model);
    }

    public async Task<IActionResult> RoomList(int roomCount, DateOnly CheckInDate, DateOnly CheckOutDate)
    {
        HotelRoomListModel model = new HotelRoomListModel();
        var hotelId = User.HotelList().FirstOrDefault();
        model.roomCount = roomCount;
        model.roomList = await _roomSearchService.GetRooms(CheckInDate, CheckOutDate, hotelId);
        var viewData = await RenderPartialViewToStringAsync("_partialRoomCountList", model);
        return Json(new ResponseModel<string>()
        {
            Succeeded = true,
            Data = viewData,
        });
    }

    public async Task<IActionResult> PriceList(Guid BeddingRoomTypeMatrixId, DateOnly CheckInDate, DateOnly CheckOutDate, Guid RatePlanId)
    {
        var model = await _roomSearchService.PriceList(BeddingRoomTypeMatrixId, CheckInDate, CheckOutDate, RatePlanId);
        return Json(model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> BookNow(HotelReservationModel data)
    {
        var response = await _roomSearchService.CreateBooking(data);
        return Json(response);
    }

    [HttpGet]
    public async Task<IActionResult> ReservationDetail(string Id)
    {
        var data = await _roomSearchService.ReservationRoom(Id);
        data.RoomNumberList = await _roomSearchService.ReservationRoom(data.RoomList.Select(x => x.HotelRoomTypeId).ToList());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> ReservationDetail(ReservationRoomListModel model)
    {
        var data = await _roomSearchService.CreateReservation(model);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> UserReservationDetail(ReservationIndexingModel model)
    {
        var viewData = await RenderPartialViewToStringAsync("_partialUserReservationDetail", model);
        return Json(new ResponseModel<string>()
        {
            Succeeded = true,
            Data = viewData,
        });
    }
}
