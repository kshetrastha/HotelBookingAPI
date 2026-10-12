using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Interface.UserBooking;
using HotelBooking_Client.Models.Loyalty;
using HotelBooking_Client.Models.UserBooking;
using HotelBooking_Client.Models.UserModels;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers
{
    public class UserProfileController : BaseController
    {
        private readonly IUserProfileService _userProfileService;
        private readonly IUserBookingService _userBookingService;

        public UserProfileController(IUserProfileService userProfileService, IUserBookingService userBookingService)
        {
            _userProfileService = userProfileService;
            _userBookingService = userBookingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _userProfileService.GetProfile(User.GetUserId());
            return View(model);
        }

        public async Task<IActionResult> Profile()
        {
            var model = await _userProfileService.GetProfile(User.GetUserId());
            return View(model);
        }

        public async Task<IActionResult> Update(UserDetailsModel model)
        {
            var response = await _userProfileService.Update(model);
            return Json(response);
        }

        public async Task<IActionResult> MyBooking()
        {
            var data = await _userBookingService.GetList(new UserBookingPaginationModel()
            {
                UserId = User.GetUserId()
            });
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetList(UserBookingPaginationModel model)
        {
            model.UserId = User.GetUserId();
            var data = await _userBookingService.GetList(model);
            return PartialView("_partialBookingList", data);
        }

        public async Task<IActionResult> Loyalty()
        {
            var data = await _userBookingService.GetList(new LoyaltyPaginationModel()
            {
                UserId = User.GetUserId()
            });
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> LoyaltyAsync(LoyaltyPaginationModel model)
        {
            model.UserId = User.GetUserId();
            var data = await _userBookingService.GetList(model);
            return PartialView("_partialUserLoyaltyList", data);
        }
    }
}
