using Application.Interface;
using Application.Models.Account;
using Application.Models.Users;
using Application.ServiceExtension;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {

        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            ViewData["returnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) ? returnUrl : "/";
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync(LoginModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);
            try
            {
                await _accountService.GetToken(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            if (returnUrl != "/")
                return Redirect(returnUrl);
            var hotelList = User.HotelList();
            if (User.IsSuperAdmin() || (User.RoleList() != null && User.RoleList().Contains("Admin")))
                return RedirectToAction("Index", "Dashboard", new { area = "SuperAdmin" });
            else if (User.IsFrontDesk())
                return RedirectToAction("Index", "Home", new { area = "FrontDesk" });
            else if (hotelList != null && hotelList.Count == 1)
                return RedirectToAction("Edit", "Hotel", new { area = "SuperAdmin", @HotelId = hotelList[0] });
            return RedirectToAction("Index", "Dashboard", new { area = "SuperAdmin" });

        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var response = await _accountService.GetUserDetail();
            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> ProfileAsync(UserDetailsDtos model)
        {
            if (!ModelState.IsValid)
                return View(model);
            model = await _accountService.UpdateUsers(model);
            return View(model);
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        public async Task<IActionResult> UnAuthorized()
        {
            return View();
        }

    }
}
