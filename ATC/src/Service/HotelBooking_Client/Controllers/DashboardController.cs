using HotelBooking_Client.Interface.DynamicPage;
using HotelBooking_Client.Interface.IpAPI;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace HotelBooking_Client.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly IDynamicPageService _dynamicPageService;
        private readonly IGeoLocationService _geo;

        public DashboardController(IDynamicPageService dynamicPageService, IGeoLocationService geo)
        {
            _dynamicPageService = dynamicPageService;
            _geo = geo;
        }

        public async Task<IActionResult> Index()
        {
            string ip = GetClientIp();
            try
            {
                var location = await _geo.GetLocationAsync(ip);

                if (location?.Status == "success")
                {
                    var DetectedCountryCode = location.CountryCode ?? "";
                    var DetectedCountryName = location.Country ?? "";
                    ViewData["IpCountry"] = DetectedCountryCode;
                }
            }
            catch
            {
                // Silently fail — user will manually select nationality
            }
            return View("IndexATC");
        }
        private string GetClientIp()
        {
            // Check for IP from reverse proxy / load balancer first
            string ip = HttpContext.Request.Headers["X-Forwarded-For"].ToString();

            if (!string.IsNullOrWhiteSpace(ip))
            {
                // X-Forwarded-For can contain multiple IPs — take the first (real client)
                ip = ip.Split(',')[0].Trim();
            }
            else
            {
                ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            }

            // Convert IPv6 loopback to IPv4 for local development
            if (ip == "::1" || ip == "127.0.0.1")
                ip = "8.8.8.8"; // Google's IP — used for local dev testing only

            return ip;
        }
        [Route("Dashboard/{settingType}")]
        public async Task<IActionResult> DynamicPage(Enum.DynamicPage settingType)
        {
            var data = await _dynamicPageService.Detail(settingType);
            return View(data.Data);
        }
    }
}
