using HotelBooking_Client.Enum;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Interface.PaymentIntegration;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.Models.PrologueAPI;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Text.RegularExpressions;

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
                        Adult = model.PAX.Sum(x => x.Adult),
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
            data.Source = model.Source;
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
        /// for travel prologue

        [HttpPost]
        public async Task<IActionResult> RoomConfirmationTP(CheckOutHotelModel model)
        {
            return PartialView("_partialRoomConfirmPrologue", model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Checkout([FromQuery] HotelCheckoutModel model)
        {
            model.Room = model.PAX.Count;
            var data = await _hotelService.RoomConfirmation(model);
            return View(data);
        }
        [HttpGet]
        [Authorize]
        /// for travel prologue
        public async Task<IActionResult> RoomCheckout(CheckOutHotelModel model)
        {
            var resp = await _hotelService.GetRoomRates(model);
            return View(resp.Data ?? model);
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
            if (model.PaymentType == "SenangPay")
            {

                var senangPayModel = await _hotelService.GetPaymentURL(data.Data);
                data.Data = await RenderPartialViewToStringAsync("_partialSenangPayForm", senangPayModel);
                return Json(data);
            }
            else if (model.PaymentType == "GVC-BEP20" || model.PaymentType == "USDT-BEP20")
            {
                var respModel = new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = data.Message
                };
                var cregispayModel = await _hotelService.GetCregisAddress(new Models.Cregis.CregisAddressRequest
                {
                    BookingRef = data.Data,
                    Amount = (decimal)(totalPrice - useLoyaltyPoint),
                    ClientId = User.GetUserId(),
                    ChainType = model.PaymentType,
                    Currency = "MYR",
                    BookingSource = CregisBookingSource.Hotel,
                });
                var cregisModel = cregispayModel.Data;
                if (string.IsNullOrEmpty(cregisModel?.Data?.Address))
                {
                    return Json(new ResponseModel<string>()
                    {
                        Message = "Payment Initialization Failed",
                        Succeeded = false,
                    });

                }
                cregisModel.Data.BookingOrderId = data.Data;
                respModel.Data = await RenderPartialViewToStringAsync("_partialCregisAddress", cregisModel.Data);
                return Json(respModel);
            }
            else
            {
                data.Succeeded = false;
                data.Message += ". Could Not innitiate payment. Contact admin";
                return Json(data);

            }


        }
        /// <summary>
        /// Travel Prologue checkout - book room and initiate payment
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> BookRooms(CheckOutHotelModel model)
        {
            model.UserId = User.GetUserId();
            var data = await _hotelService.BookTravelPrologueRooms(model);
            if (data.Succeeded)
            {
                if (model.PaymentType == "SenangPay")
                {
                    var respModel = new ResponseModel<string>()
                    {
                        Succeeded = true,
                        Message = data.Message
                    };
                    var senangPayModel = await _hotelService.GetPaymentURLForTP(data.Data.Id.ToString());
                    respModel.Data = await RenderPartialViewToStringAsync("_partialSenangPayForm", senangPayModel);
                    return Json(respModel);
                }
                else if (model.PaymentType == "GVC-BEP20" || model.PaymentType == "USDT-BEP20")
                {
                    var respModel = new ResponseModel<string>()
                    {
                        Succeeded = true,
                        Message = data.Message
                    };
                    var senangPayModel = await _hotelService.GetCregisAddress(new Models.Cregis.CregisAddressRequest
                    {
                        BookingRef = data.Data.Id.ToString(),
                        Amount = data.Data.Amount + data.Data.Surcharge,
                        ClientId = User.GetUserId(),
                        ChainType = model.PaymentType,
                        Currency = "SGD",
                        BookingSource = CregisBookingSource.TpHotel,
                    });
                    var cregisModel = senangPayModel.Data;
                    if (string.IsNullOrEmpty(cregisModel?.Data?.Address))
                    {
                        return Json(new ResponseModel<string>()
                        {
                            Message = "Payment Initialization Failed",
                            Succeeded = false,
                        });

                    }
                    cregisModel.Data.BookingOrderId = data.Data.Id.ToString();
                    respModel.Data = await RenderPartialViewToStringAsync("_partialCregisAddress", cregisModel.Data);
                    return Json(respModel);
                }
                else
                {
                    data.Succeeded = false;
                    data.Message += ". Could Not innitiate payment. Contact admin";
                    return Json(data);

                }
            }
            return Json(data);
        }
        /// <summary>
        /// cancel fror Travel Prologue API
        /// </summary>
        /// <param name="BookingNumber"></param>
        /// <returns></returns>
        /// 

        [Authorize]
        public async Task<IActionResult> Cancel(string Id)
        {
            var bookingOrderId = Guid.Parse(Id);
            var resp = await _hotelService.CancelBooking(new CancelBooking
            {
                BookingOrderId = bookingOrderId,
            });
            return Json(resp);
        }

        [Authorize]
        public async Task<IActionResult> GetPaymentStatus(string BookingNumber)
        {
            var data = await _hotelService.GetPaymentStatus(BookingNumber);
            return Json(data);
        }


        [Authorize]
        public async Task<IActionResult> Complete(SenangPayResponseModel model)
        {
            if (Regex.IsMatch(model.order_id, "PKG"))
            {
                return RedirectToAction("Complete", "Package", model);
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
            if (Id.StartsWith("TP-"))
            {
                return View("BookingDetailPrologue", data);
            }
            else
            {
                return View("Complete", data);
            }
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
