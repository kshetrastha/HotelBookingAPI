using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Enum;
using Application.Interface.SuperAdmin.Booking;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Interface.SuperAdmin.Payment;
using Application.Interface.SuperAdmin.Tenants;
using Application.Models.Common;
using Application.Models.SuperAdmin.Booking.UserBooking;
using Application.Models.SuperAdmin.Payment.HotelTransaction;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Application.Areas.SuperAdmin.Controllers.Payment
{
    public class TransactionsController : SuperAdminBaseController
    {
        private readonly ITransactionService _transactionService;
        private readonly IBookingService _bookingService;
        private readonly IHotelUtilitiesService _hotelUtilities;
        private readonly ITenantService _tenantService;


        public TransactionsController(ITransactionService transactionService, IBookingService bookingService, IHotelUtilitiesService hotelUtilities, ITenantService tenantService)
        {
            _transactionService = transactionService;
            _bookingService = bookingService;
            _hotelUtilities = hotelUtilities;
            _tenantService = tenantService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelTransaction)]
        public async Task<IActionResult> Hotel()
        {
            var data = await _transactionService.GetAll(new HotelTransactionPaginationModel());

            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.HotelTransaction)]
        public async Task<IActionResult> HotelAsync(HotelTransactionPaginationModel data)
        {
            data = await _transactionService.GetAll(data);
            return PartialView("_partialHotelTransactionList", data);
        }

        [HasPermission(DefaultActions.View, DefaultResource.UserTransaction)]
        public async Task<IActionResult> User()
        {
            var data = await _bookingService.GetList(new UserBookingPaginationModel());
            data.HoteList = await _hotelUtilities.GetHotelDropdown(String.Empty);
            data.TenantList = await _tenantService.GetAllAsync();

            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.UserTransaction)]
        public async Task<IActionResult> UserAsync(UserBookingPaginationModel model)
        {
            var data = await _bookingService.GetList(model);
            return PartialView("_partialUserBookingList", data);
        }

        public async Task<IActionResult> UserBookingDetail(string BookingNumber, TransactionForEnum type)
        {
            if (type == TransactionForEnum.HotelBooking)
            {
                var model = await _bookingService.BookingDetail(BookingNumber);
                return PartialView("_partialBookingDetail", model);
            }
            else if(type==TransactionForEnum.TravelAffiliates)
            {
                var model = await _bookingService.BookingDetailForTp(BookingNumber);
                return PartialView("_partialBookingDetail", model);
            }
            else
            {
                var model = await _bookingService.PackageBookingDetail(BookingNumber);
                return PartialView("_partialPackageBookingDetail", model);
            }
        }

        [HasPermission(DefaultActions.View, DefaultResource.UserTransaction)]
        public async Task<IActionResult> Loyalty()
        {
            var data = await _bookingService.GetList(new LoyaltyPaginationModel());
            data.HoteList = await _hotelUtilities.GetHotelDropdown(String.Empty);
            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.UserTransaction)]
        public async Task<IActionResult> LoyaltyAsync(LoyaltyPaginationModel model)
        {
            var data = await _bookingService.GetList(model);
            return PartialView("_partialUserLoyaltyList", data);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateStatus(StatusTransactionModel model)
        {
            return PartialView(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatusHandle(StatusTransactionModel model)
        {
            var data = await _transactionService.UpdateHotelTransaction(model);
            return Json(data);
        }
    }
}
