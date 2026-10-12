using FrontDesk.Interface.Account;
using FrontDesk.Models.Account;
using FrontDesk.ServiceExtension;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FrontDesk.Controllers;
public class AccountController : BaseController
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
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Dashboard");
    }
}
