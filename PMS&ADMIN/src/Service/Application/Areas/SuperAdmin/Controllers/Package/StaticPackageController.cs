using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.Region;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.Package;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Package;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;

namespace Application.Areas.SuperAdmin.Controllers.Package;

public class StaticPackageController : SuperAdminBaseController
{
    private readonly IPackageService _packageService;
    private readonly IRegionService _regionService;
    private readonly IHotelService _hotelService;

    public StaticPackageController(IPackageService packageService, IRegionService regionService, IHotelService hotelService)
    {
        _packageService = packageService;
        _regionService = regionService;
        _hotelService = hotelService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var data = await _packageService.GetList(new StaticPackagePaginationModel());
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(StaticPackagePaginationModel model)
    {
        var data = await _packageService.GetList(model);
        return PartialView("_partialStaticPackageList", data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new StaticPackageCreateModel();
        model.CityId = model.Destination.Select(x => x.CityId).ToList();
        model.CountryList = await _regionService.GetCountriesDropdown("Malaysia", model.CountryId);
        return View(model);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Create(StaticPackageCreateModel model)
    {
        model.Destination = model.CityId.Select(x => new DestinationCreateUpdateModel()
        {
            CityId = x,
            Id = Guid.Empty,
            StaticDetailId = Guid.Empty,
            CityName = string.Empty
        }).ToList();
        model.OperationDays = "1,2,3,4,5,6,7";
        var result = await _packageService.Create(model);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> Update(Guid Id)
    {
        var data = await _packageService.GetDetail(Id);
        data.CountryList = await _regionService.GetCountriesDropdown("Malaysia", data.CountryId);
        data.CityId = data.Destination.Select(x => x.CityId).ToList();
        data.CityList = await _regionService.CityListFromIds(data.CityId);
        return View(data);
    }

    [HttpPost, FormValidator]
    public async Task<IActionResult> Update(StaticPackageDto model)
    {
        // Add new cities
        model.Destination.AddRange(
            model.CityId
                .Where(newId => !model.Destination.Any(d => d.CityId == newId))
                .Select(newId => new DestinationCreateUpdateModel
                {
                    CityId = newId,
                    Id = Guid.Empty,
                    StaticDetailId = Guid.Empty,
                    CityName = string.Empty
                })
        );

        // Remove cities that are no longer selected
        model.Destination.RemoveAll(d => !model.CityId.Contains(d.CityId));

        model.OperationDays = "1,2,3,4,5,6,7";
        var result = await _packageService.Update(model);
        return Json(result);
    }

    #region Cancellation

    [HttpGet]
    public async Task<IActionResult> Cancellation(Guid Id)
    {
        List<PackageCancelationDto> model = new();
        model = await _packageService.CancellationList(Id);
        ViewData["StaticPackageId"] = Id;
        return PartialView("_partialCancellationList", model);
    }

    [HttpGet]
    public async Task<IActionResult> GetCancellation(Guid? Id)
    {
        PackageCancelationDto model = new();
        if (Id != null && Id != Guid.Empty)
            model = await _packageService.CancellationDetail(Id.Value);
        return PartialView("_partialCancellationCreateUpdate", model);
    }

    [HttpPost]
    public async Task<IActionResult> CancellationUpdate(PackageCancelationDto model)
    {
        if (model.Id != Guid.Empty)
            return Json(await _packageService.UpdateCancellation(model));

        return Json(await _packageService.CreateCancellation(model));
    }

    #endregion

    #region Itinerary
    [HttpGet]
    public async Task<IActionResult> Itinerary(Guid Id)
    {
        PackageItineraryMasterModel model = new();
        model.Itinerary = await _packageService.GetItinerary(Id);
        model.ItineraryList = await _packageService.DayToDayItinerary(Id);
        ViewData["StaticPackageId"] = Id;
        return PartialView("_partialPackageItinerary", model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateItinerary(CreateUpdateItineraryModel model, IFormFile? File)
    {
        // upload and update file detail if new image is here
        if (File != null && File.Length > 0)
        {
            var imageModel = new FileUploadModel()
            {
                FileLocation = $"Package/{model.Id}/Cancellation",
                Files = new List<IFormFile>() { File }
            };
            var imgResponse = await _hotelService.ImageUpload(imageModel);
            model.FileDetailId = imgResponse.Data.FirstOrDefault();
        }
        var response = await _packageService.CreateItinerary(model);
        return Json(response);
    }
    #endregion

    #region Day To Day Itinerary

    [HttpGet]
    public async Task<IActionResult> DayToDayItinerary(Guid Id)
    {
        var response = await _packageService.DayToDayItinerary(Id);
        return PartialView("_partialDayByDayItinerary", response);
    }

    [HttpGet]
    public async Task<IActionResult> DayToDayItineraryDetail(Guid Id)
    {
        var response = await _packageService.DayToDayItineraryDetail(Id);
        return PartialView("_partialDayByDayItineraryCreateUpdate", response);
    }

    [HttpPost]
    public async Task<IActionResult> DayByDayItineraryUpdate(DayToDayItineraryCreateUpdateModel model)
    {
        var response = await _packageService.CreateUpdateDayToDayItinerary(model);
        return Json(response);
    }

    #endregion

    #region Images

    [HttpGet]
    public async Task<IActionResult> PackageImage(Guid Id)
    {
        ViewData["StaticPackageId"] = Id;
        var data = await _packageService.GetFiles(Id);
        return PartialView("_partialPackageImage", data);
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
                FileLocation = $"Package/{Id}",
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
        StaticPackagePriceModel model = new();
        model.Id = Id;
        model.PriceField = await _packageService.MasterPrice(Id);
        model.PriceList = await _packageService.PriceList(Id);
        return PartialView("_partialPackagePrice", model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePrice(StaticPackagePriceModel model)
    {
        var response = await _packageService.UpdatePrice(model);
        return Json(response);
    }
    #endregion

    #region Hotel
    [HttpGet]
    public async Task<IActionResult> Hotel(Guid Id)
    {
        var model = await _packageService.Hotel(Id, "");
        ViewData["StaticPackageId"] = Id;
        return PartialView("_partialHotelList", model);
    }

    [HttpGet]
    public async Task<IActionResult> HotelSelectList(Guid Id, string? Keyword)
    {
        var data = await _packageService.Hotel(Id, Keyword);
        return PartialView("_partialSelectHotel", data);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateHotel(PackageHotelCreateUpdateModel model)
    {
        var response = await _packageService.AddUpdateHotel(model);
        return Json(response);
    }
    #endregion
}
