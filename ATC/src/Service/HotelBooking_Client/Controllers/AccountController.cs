using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Models.Account;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using HotelBooking_Client.Models.UserModels;
using Microsoft.AspNetCore.Authorization;

namespace HotelBooking_Client.Controllers
{
    [AllowAnonymous]
    public class AccountController : BaseController
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> Login(string? returnUrl)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return View(new LoginModel() { ReturnURL = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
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
            if (!string.IsNullOrWhiteSpace(model.ReturnURL))
                return Redirect(model.ReturnURL);
            return RedirectToAction("Index", "Dashboard");
        }

        public async Task<IActionResult> SignUp()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return View(new UserCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(UserCreateModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            model.UserType = Enum.UserType.Client;
            model.UserName = model.Email;
            model.MiddleName = model.MiddleName ?? string.Empty;
            return Json(await _accountService.Register(model));
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Dashboard");
        }

    }
}
