using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Coupon;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Coupon.CouponDetail;
using Application.Models.SuperAdmin.Transfer.TransferDetail;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Application.Areas.SuperAdmin.Controllers.Coupon;
public class CouponController : SuperAdminBaseController
{
    private readonly ICouponDetailService _couponDetailService;
    private readonly IHotelUtilitiesService _hotelUtilitiesService;

    public CouponController(ICouponDetailService couponDetailService, IHotelUtilitiesService hotelUtilitiesService)
    {
        _couponDetailService = couponDetailService;
        _hotelUtilitiesService = hotelUtilitiesService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _couponDetailService.GetList(new CouponPaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(CouponPaginationModel model)
    {
        var data = await _couponDetailService.GetList(model);
        return PartialView("_partialCouponList", data);
    }

    public async Task<IActionResult> Create()
    {
        var model = new CouponDetailWithService();
        model.HotelList = await _hotelUtilitiesService.GetHotelDropdownModel("");
        return View(model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Create(CouponDetailCreateModel model)
    {
        var result = await _couponDetailService.Create(model);
        return Json(result);
    }

    public async Task<IActionResult> Update(Guid Id)
    {
        var model = await _couponDetailService.GetDetail(Id);
        model.HotelList = await _hotelUtilitiesService.GetHotelDropdownModel("");
        model.HotelIds = model.CouponServiceRestriction?.Where(x => x.TargetType == Enum.TransactionForEnum.HotelBooking).Select(x => x.TargetId).ToList();
        return View("Create", model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Update(CouponDetailUpdateModel model)
    {
        var result = await _couponDetailService.Update(model);
        return Json(result);
    }
}
