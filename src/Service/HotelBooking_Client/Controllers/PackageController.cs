using HotelBooking_Client.Enum;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Interface.Package;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Package;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers;
public class PackageController : BaseController
{
    private readonly IStaticPackageService _packageService;
    private readonly IUtilitiesService _utilsService;
    private readonly IUserProfileService _userProfileService;

    public PackageController(IStaticPackageService packageService, IUtilitiesService utilitiesService, IUserProfileService userProfileService)
    {
        _packageService = packageService;
        _utilsService = utilitiesService;
        _userProfileService = userProfileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(StaticPackagePaginationModel model)
    {
        var data = await _packageService.GetList("", model.PageNum, false, model.Room, model.Adult, model.Child, model.CheckInDate);
        model.DataList = data.DataList;
        model.TotalRows = data.TotalRow;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(StaticPackagePaginationModel model)
    {
        var data = await _packageService.GetList(model.Keyword, model.PageNum, false, model.Room, model.Adult,
            model.Child, model.CheckInDate);
        model.DataList = data.DataList;
        model.TotalRows = data.TotalRow;
        return PartialView("_partialPackageDataList", model);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(StaticPackageDetailSearchModel request)
    {
        var model = await _packageService.Detail(request);
        model.Images = await _utilsService.GetFiles(request.Id);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> RecommendationList(StaticPackageDetailModel model)
    {
        var data = new List<FeaturedPackageDto>();
        var result = await _packageService.GetList("", 1, false, model.Room, model.Adult,
            model.Child, model.CheckInDate, true, model.Destination, model.Id);
        data = result?.DataList ?? new List<FeaturedPackageDto>();
        return PartialView("_partialRecommendationList", data);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Checkout(PackageSearchModel model)
    {
        model.Detail = await _packageService.ListSingle(model.PackageId);
        model.PriceList = await _packageService.PriceDetail(model.PackageId);
        return View(model);
    } 

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> TotalPrice(PackageSearchModel model)
    {
        if (!ValidLoyaltyAmount(model))
            return Json(new ResponseModel<string>()
            {
                Succeeded = false,
                Message = "Cannot use specified loyalty point."
            });
        if (model.Amount(User.GetLoyaltyPoint()) < 2)
            return Json(new ResponseModel<string>()
            {
                Succeeded = false,
                Message = "Amount cannot be less than 2 MYR."
            });
        var view = await RenderPartialViewToStringAsync("_partialTotalPrice", model);
        return Json(new ResponseModel<string>()
        {
            Succeeded = true,
            Data = view,
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateBooking(PackageSearchModel model)
    {
        var data = await _packageService.CreateBooking(model);
        if (!data.Succeeded)
            return Json(data);

        var totalPrice = model.RoomsSelected.Sum(x => x.TotalPrice);
        var useLoyaltyPoint = GetLoyaltyAmount(model);

        if (useLoyaltyPoint == totalPrice) //// case when booking is free
        {
            data.Data = await RenderPartialViewToStringAsync("_partialFreeBooking", data);
            return Json(data);
        }

        var senangPayModel = await _packageService.GetPaymentURL(data.Data);
        data.Data = await RenderPartialViewToStringAsync("_partialSenangPayForm", senangPayModel);
        return Json(data);
    }

    [Authorize]
    public async Task<IActionResult> Complete(SenangPayResponseModel model)
    {
        await _packageService.CompleteBooking(model);
        await _userProfileService.UpdateLoyaltyPoint(User.GetUserId());
        return RedirectToAction("BookingDetail", "Package", new { Id = model.order_id });
    }

    [Authorize]
    public async Task<IActionResult> BookingDetail(string Id)
    {
        var data = await _packageService.BookingDetail(Id);
        return View(data);
    }

    public async Task<IActionResult> GetFeatured()
    {
        var model = await _packageService.GetList("", 1, true, 1, 1, 0, DateOnly.FromDateTime(DateTime.Now));
        return PartialView("_partialFeaturepackageList", model.DataList);
    }

    private bool ValidLoyaltyAmount(PackageSearchModel model)
    {
        var userLoyaltyPoint = User.GetLoyaltyPoint();
        var totalPrice = model.RoomsSelected.Sum(x => x.TotalPrice);
        decimal useLoyaltyAmount = GetLoyaltyAmount(model);
        if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
        {
            if (userLoyaltyPoint < model.LoyaltyPoint)
                return false;
        }
        return totalPrice >= useLoyaltyAmount;
    }

    private decimal GetLoyaltyAmount(PackageSearchModel model)
    {
        var userLoyaltyPoint = User.GetLoyaltyPoint();
        decimal useLoyaltyAmount = 0;
        if (model.UseLoyaltyPoint == LoyaltyDropdown.UseAll)
            return useLoyaltyAmount = userLoyaltyPoint;
        else if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
            return useLoyaltyAmount = model.LoyaltyPoint;
        return useLoyaltyAmount;
    }
}
