using HotelBooking_Client.Enum;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Interface.Transfer;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.Models.Transfer;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers;
public class TransferController : BaseController
{
    private readonly ITransferService _transferService;
    private readonly IUtilitiesService _utilsService;
    private readonly IUserProfileService _userProfileService;

    public TransferController(ITransferService transferService, IUtilitiesService utilsService, IUserProfileService userProfileService)
    {
        _transferService = transferService;
        _utilsService = utilsService;
        _userProfileService = userProfileService;
    }

    public async Task<IActionResult> Index(TransferPaginationModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.From) && !string.IsNullOrWhiteSpace(model.To))
            model = await _transferService.GetList(model);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_partialTransferList", model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> GetMoreData(TransferPaginationModel model)
    {
        var data = await _transferService.GetList(model);
        return PartialView("_partialDataOnlyListDiv", data);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(TransferDetailSearchModel model)
    {
        var data = await _transferService.GetDetail(model);
        data.Images = await _utilsService.GetFiles(model.Id);
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> Price(TransferPriceSearchModel model)
    {
        var data = await _transferService.Price(model);
        return Json(data);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> CheckOut(TransferCheckoutModel model)
    {
        model.TransferDetail = await _transferService.Detail(model.TransferDetailId);
        return View(model);
    }


    [Authorize]
    public async Task<IActionResult> Complete(SenangPayResponseModel model)
    {
        await _transferService.CompleteBooking(model);
        await _userProfileService.UpdateLoyaltyPoint(User.GetUserId());
        return RedirectToAction("BookingDetail", "Transfer", new { Id = model.order_id });
    }

    [Authorize]
    public async Task<IActionResult> BookingDetail(string Id)
    {
        var data = await _transferService.BookingDetail(Id);
        return View(data);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateBooking(TransferCheckoutModel model)
    {
        var data = await _transferService.CreateBooking(model);
        if (!data.Succeeded)
            return Json(data);

        var senangPayModel = await _transferService.GetPaymentURL(data.Data);
        data.Data = await RenderPartialViewToStringAsync("_partialSenangPayForm", senangPayModel);
        return Json(data);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> TotalPrice(TransferCheckoutModel model)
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
        var view = await RenderPartialViewToStringAsync("_partialTransferTotalPrice", model);
        return Json(new ResponseModel<string>()
        {
            Succeeded = true,
            Data = view,
        });
    }

    private bool ValidLoyaltyAmount(TransferCheckoutModel model)
    {
        var userLoyaltyPoint = User.GetLoyaltyPoint();
        var totalPrice = model.TotalAmount;
        decimal useLoyaltyAmount = GetLoyaltyAmount(model);
        if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
        {
            if (userLoyaltyPoint < model.LoyaltyPoint)
                return false;
        }
        return totalPrice >= useLoyaltyAmount;
    }

    private decimal GetLoyaltyAmount(TransferCheckoutModel model)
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
