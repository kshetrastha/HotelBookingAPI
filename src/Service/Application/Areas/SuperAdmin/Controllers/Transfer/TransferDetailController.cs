using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Transfer.TransferCancellation;
using Application.Models.SuperAdmin.Transfer.TransferDetail;
using Application.Models.SuperAdmin.Transfer.TransferPrice;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Areas.SuperAdmin.Controllers.Transfer;
public class TransferDetailController : SuperAdminBaseController
{
    private readonly ITransferDetailService _transferDetailService;
    private readonly ISubCategoryService _subCategoryService;
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly ITransferZoneService _transferZoneService;
    private readonly IHotelService _hotelService;

    public TransferDetailController(ITransferDetailService transferDetailService, ISubCategoryService subCategoryService,
        IVehicleTypeService vehicleTypeService, ITransferZoneService transferZoneService, IHotelService hotelService)
    {
        _transferDetailService = transferDetailService;
        _subCategoryService = subCategoryService;
        _vehicleTypeService = vehicleTypeService;
        _transferZoneService = transferZoneService;
        _hotelService = hotelService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _transferDetailService.GetList(new TransferDetailPaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(TransferDetailPaginationModel model)
    {
        var data = await _transferDetailService.GetList(model);
        return PartialView("_partialTransferDetailList", data);
    }

    public async Task<IActionResult> Create()
    {
        var model = new TransferDetailCreateModel();
        model.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        return View(model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Create(TransferDetailCreateModel model)
    {
        model.OperationDays = "1,2,3,4,5,6,7";
        var result = await _transferDetailService.Create(model);
        return Json(result);
    }

    public async Task<IActionResult> Update(Guid Id)
    {
        var data = await _transferDetailService.GetDetail(Id);
        data.CategoryList = await _subCategoryService.GetCategory(string.Empty);
        data.SubCategoryList = await _subCategoryService.GetSubCategory(data.ProductCategoryId, string.Empty);

        data.VehicleTypeList = (await _vehicleTypeService.Dropdown(string.Empty))
            .Select(v => new SelectListItem
            {
                Value = v.Value,
                Text = v.Text,
                Selected = data.VehicleTypeIds != null && data.VehicleTypeIds.Contains(Guid.Parse(v.Value))
            }).ToList();

        data.ZoneFromList = (await _transferZoneService.Dropdown(data.CityFromId, string.Empty))
            .Select(z => new SelectListItem
            {
                Value = z.Value,
                Text = z.Text,
                Selected = data.ZoneFromIds != null && data.ZoneFromIds.Contains(Guid.Parse(z.Value))
            }).ToList();

        data.ZoneToList = (await _transferZoneService.Dropdown(data.CityToId, string.Empty))
            .Select(z => new SelectListItem
            {
                Value = z.Value,
                Text = z.Text,
                Selected = data.ZoneToIds != null && data.ZoneToIds.Contains(Guid.Parse(z.Value))
            }).ToList();

        return View(data);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Update(TransferDetailUpdateModel model)
    {
        model.OperationDays = "1,2,3,4,5,6,7";
        var result = await _transferDetailService.Update(model);
        return Json(result);
    }

    #region Cancellation

    [HttpGet]
    public async Task<IActionResult> Cancellation(Guid Id)
    {
        List<TransferCancellationDto> model = new();
        model = await _transferDetailService.CancellationList(Id);
        ViewData["TransferDetailId"] = Id;
        return PartialView("_partialTransferCancellationList", model);
    }

    [HttpGet]
    public async Task<IActionResult> GetCancellation(Guid? Id)
    {
        TransferCancellationDto model = new();
        if (Id != null && Id != Guid.Empty)
            model = await _transferDetailService.CancellationDetail(Id.Value);
        return PartialView("_partialTransferCancellationCreateUpdate", model);
    }

    [HttpPost]
    public async Task<IActionResult> CancellationUpdate(TransferCancellationDto model)
    {
        if (model.Id != Guid.Empty)
            return Json(await _transferDetailService.UpdateCancellation(model));
        return Json(await _transferDetailService.CreateCancellation(model));
    }

    #endregion

    #region Images

    [HttpGet]
    public async Task<IActionResult> Image(Guid Id)
    {
        ViewData["TransferDetailId"] = Id;
        var data = await _transferDetailService.GetFiles(Id);
        return PartialView("_partialTransferImage", data);
    }

    [HttpPost]
    public async Task<IActionResult> UploadImages(Guid Id, List<IFormFile>? Files, List<Guid>? DeletedFile)
    {
        ResponseModel<string> result = new();
        if (DeletedFile is not null && DeletedFile.Any())
        {
            result = await _hotelService.DeleteImagesById(DeletedFile);
        }
        ;

        if (Files != null && Files.Any())
        {
            var imageModel = new FileUploadModel()
            {
                FileLocation = $"Transfer/{Id}",
                Files = Files
            };

            var imgUploadResponse = await _hotelService.ImageUpload(imageModel);
            if (imgUploadResponse.Data != null && imgUploadResponse.Succeeded == true)
            {
                var FilesIds = new SaveImageIdsModel()
                {
                    FileIds = imgUploadResponse.Data,
                    Id = Id,
                    FileTypeId = new Guid()
                };
                result = await _hotelService.UpLoadHotelImage(FilesIds);
            }
        }
        return Json(result);
    }
    #endregion

    #region Price
    [HttpGet]
    public async Task<IActionResult> Price(Guid Id)
    {
        TransferPriceDetailListDto model = new();
        model = await _transferDetailService.PriceList(Id);
        model.VehicleList = await _transferDetailService.VehicleList(Id);
        return PartialView("_partialTransferPriceList", model);
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrice(Guid Id, DateOnly SaleStartDate, DateOnly SaleEndDate, DateOnly TravelStart, DateOnly TravelEnd)
    {
        TransferPriceCreateModelWithVehicleType model = new();
        model.TransferDetailId = Id;
        model.SaleStartDate = SaleStartDate;
        model.SaleEndDate = SaleEndDate;
        model.TravelStart = TravelStart;
        model.TravelEnd = TravelEnd;
        model.VehicleList = await _transferDetailService.VehicleList(Id);
        return PartialView("_partialTransferPriceCreate", model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> CreatePrice(TransferDetailPriceCreateModel model)
    {
        var result = await _transferDetailService.CreatePrice(model);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> UpdatePrice(Guid Id)
    {
        TransferPriceWithVehicleTypeDto model = new();
        model = await _transferDetailService.PriceDetail(Id);
        model.VehicleList = await _transferDetailService.VehicleList(model.TransferDetailId);
        return PartialView("_partialTransferPriceUpdate", model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> UpdatePrice(TransferPriceDetailDto model)
    {
        var result = await _transferDetailService.UpdatePrice(model);
        return Json(result);
    }

    #endregion
}
