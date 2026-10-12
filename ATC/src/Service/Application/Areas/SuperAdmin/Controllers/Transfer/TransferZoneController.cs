using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.SuperAdmin.Transfer.TransferZone;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Transfer;

public class TransferZoneController : SuperAdminBaseController
{
    private readonly ITransferZoneService _transferZoneService;
    private readonly ITransferPlaceService _transferPlaceService;

    public TransferZoneController(ITransferZoneService transferZoneService, ITransferPlaceService transferPlaceService)
    {
        _transferZoneService = transferZoneService;
        _transferPlaceService = transferPlaceService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _transferZoneService.GetList(new TransferZonePaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(TransferZonePaginationModel model)
    {
        var data = await _transferZoneService.GetList(model);
        return PartialView("_partialTransferZoneList", data);
    }

    public async Task<IActionResult> Create()
    {
        var model = new TransferZoneCreateModel();
        return PartialView("_partialCreateTransferZone", model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Create(TransferZoneCreateModel model)
    {
        var data = await _transferZoneService.Create(model);
        return Json(data);
    }

    public async Task<IActionResult> GetDetail(Guid Id)
    {
        var data = await _transferZoneService.GetDetail(Id);
        return PartialView("_partialUpdateTransferZone", data);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Update(TransferZoneUpdateModel model)
    {
        var data = await _transferZoneService.Update(model);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> PlaceSelectList(int cityId, string? Keyword)
    {
        var data = await _transferPlaceService.Dropdown(cityId, Keyword);
        return PartialView("_partialSelectPlace", data);
    }

    [HttpGet]
    public async Task<IActionResult> Dropdown(int Id, string? keyword)
    {
        var model = await _transferZoneService.Dropdown(Id, keyword);
        return Json(model);
    }
}
