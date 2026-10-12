using HotelBooking_Client.Enum;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Interface.PaymentIntegration;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelBooking_Client.Controllers
{
    [AllowAnonymous]
    public class HotelController : BaseController
    {
        private readonly IHotelService _hotelService;
        private readonly ISenangPayService _senangPayment;
        private readonly IUserProfileService _userProfileService;

        public HotelController(IHotelService hotelService, ISenangPayService senangPayment, IUserProfileService userProfileService)
        {
            _hotelService = hotelService;
            _senangPayment = senangPayment;
            _userProfileService = userProfileService;
        }

        public async Task<IActionResult> SearchHotel(HotelSearchModel model)
        {
            model.PageNum = 1;
            if (!string.IsNullOrWhiteSpace(model.SearchKey))
            {
                model = await _hotelService.GetData(model);
                if (model.IsAddToHistory && User.IsUserLoggedIn())
                    await _hotelService.AddHistory(new
                    {
                        Keyword = model.SearchKey,
                        CheckInDate = model.CheckInDate,
                        CheckOutDate = model.CheckOutDate,
                        Room = model.Room,
                        Adult = model.PAX.Sum(x=> x.Adult),
                        Child = model.PAX.Sum(x => x.Child)
                    });
            }
            return View(model);
        }

        public async Task<IActionResult> GetMoreResult(HotelSearchModel model)
        {
            model = await _hotelService.GetData(model);
            return PartialView("_partialHotelList", model);
        }

        public async Task<IActionResult> Detail(HotelDetailSearchModel model)
        {
            var data = await _hotelService.GetDetail(model);
            if (model.IsAddToHistory && User.IsUserLoggedIn())
                await _hotelService.AddHistory(new
                {
                    Keyword = model.SearchKey,
                    HotelId = model.HotelId,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    Room = model.Room,
                    Adult = model.PAX.Sum(x => x.Adult),
                    Child = model.PAX.Sum(x => x.Child)
                });
            data.Room = model.PAX.Count();
            return View(data);
        }

        public async Task<IActionResult> RoomDetail(Guid BeddingRoomTypeMatrixId)
        {
            var data = await _hotelService.GetDetail(BeddingRoomTypeMatrixId);
            return View("_partialRoomDetail", data);
        }

        [HttpPost]
        public async Task<IActionResult> RoomConfirmation(HotelCheckoutModel model)
        {
            return PartialView("_partialRoomConfirmation", model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Checkout([FromQuery] HotelCheckoutModel model)
        {
            model.Room = model.PAX.Count;
            var data = await _hotelService.RoomConfirmation(model);
            return View(data);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CalculateTotalPrice(HotelCheckoutModel model)
        {
            if (!ValidLoyaltyAmount(model))
                return Json(new ResponseModel<string>()
                {
                    Succeeded = false,
                    Message = "Cannot use specified loyalty point."
                });
            if (model.Amount((double)User.GetLoyaltyPoint()) < 2)
                return Json(new ResponseModel<string>()
                {
                    Succeeded = false,
                    Message = "Amount cannot be less than 2 MYR."
                });
            var view = await RenderPartialViewToStringAsync("_partialCalculateTotalPrice", model);
            return Json(new ResponseModel<string>()
            {
                Succeeded = true,
                Data = view,
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateBooking(HotelCheckoutModel model)
        {
            var data = await _hotelService.CreateBooking(model);
            if (!data.Succeeded)
                return Json(data);

            var totalPrice = model.roomList.Sum(x => x.PriceSelected);
            var useLoyaltyPoint = GetLoyaltyAmount(model);

            if (useLoyaltyPoint == totalPrice) //// case when booking is free
            {
                data.Data = await RenderPartialViewToStringAsync("_partialFreeBooking", data);
                return Json(data);
            }

            var senangPayModel = await _hotelService.GetPaymentURL(data.Data);
            data.Data = await RenderPartialViewToStringAsync("_partialSenangPayForm", senangPayModel);
            return Json(data);
        }

        [Authorize]
        public async Task<IActionResult> Complete(SenangPayResponseModel model)
        {
            if (Regex.IsMatch(model.order_id, "PKG"))
            {
                return RedirectToAction("Complete", "Package", model );
            }
            if (Regex.IsMatch(model.order_id, "TRF"))
            {
                return RedirectToAction("Complete", "Transfer", model);
            }
            var data = await _hotelService.CompleteBooking(model);
            await _userProfileService.UpdateLoyaltyPoint(User.GetUserId());
            return RedirectToAction("BookingDetail", "Hotel", new { Id = model.order_id });
        }

        [Authorize]
        public async Task<IActionResult> CompleteFree(string BookingNumber)
        {
            var data = await _hotelService.CompleteFreeBooking(BookingNumber);
            await _userProfileService.UpdateLoyaltyPoint(User.GetUserId());
            return RedirectToAction("BookingDetail", "Hotel", new { Id = BookingNumber });
        }

        public async Task<IActionResult> BookingDetail(string Id)
        {
            var data = await _hotelService.BookingDetail(Id);
            return View("Complete", data);
        }

        private bool ValidLoyaltyAmount(HotelCheckoutModel model)
        {
            var userLoyaltyPoint = (double)User.GetLoyaltyPoint();
            var totalPrice = model.roomList.Sum(x => x.PriceSelected);
            double useLoyaltyAmount = GetLoyaltyAmount(model);
            if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
            {
                if (userLoyaltyPoint < model.LoyaltyPoint)
                    return false;
            }
            return totalPrice >= useLoyaltyAmount;
        }

        private double GetLoyaltyAmount(HotelCheckoutModel model)
        {
            var userLoyaltyPoint = (double)User.GetLoyaltyPoint();
            double useLoyaltyAmount = 0;
            if (model.UseLoyaltyPoint == LoyaltyDropdown.UseAll)
                return useLoyaltyAmount = userLoyaltyPoint;
            else if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
                return useLoyaltyAmount = model.LoyaltyPoint;
            return useLoyaltyAmount;
        }
    }
}
