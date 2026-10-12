using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.SuperAdmin.Transfer.TransferPlace;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Transfer;

public class TransferPlaceController : SuperAdminBaseController
{
    private readonly ITransferPlaceService _transferPlaceService;

    public TransferPlaceController(ITransferPlaceService transferPlaceService)
    {
        _transferPlaceService = transferPlaceService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _transferPlaceService.GetList(new TransferPlacePaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(TransferPlacePaginationModel model)
    {
        var data = await _transferPlaceService.GetList(model);
        return PartialView("_partialTransferPlaceList", data);
    }

    public async Task<IActionResult> Create()
    {
        var model = new TransferPlaceCreateModel();
        return PartialView("_partialCreateTransferPlace", model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Create(TransferPlaceCreateModel model)
    {
        var data = await _transferPlaceService.Create(model);
        return Json(data);
    }

    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _transferPlaceService.GetDetail(Id);
        return PartialView("_partialUpdateTransferPlace", data);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Update(TransferPlaceUpdateModel model)
    {
        var data = await _transferPlaceService.Update(model);
        return Json(data);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var data = await _transferPlaceService.Delete(Id);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> CityDropdown(string? Keyword)
    {
        var data = await _transferPlaceService.GetCityDropdown(Keyword);
        return Json(data);
    }

}
