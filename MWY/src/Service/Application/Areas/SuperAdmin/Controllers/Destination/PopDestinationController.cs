using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.Region;
using Application.Interface.SuperAdmin.Destination;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Destination.PopularDestination;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Destination
{
    public class PopDestinationController : SuperAdminBaseController
    {
        private readonly IPopDestinService _popDestinService;
        private readonly IRegionService _regionService;
        private readonly IHotelService _hotelService;

        public PopDestinationController(IPopDestinService popDestinService, IRegionService regionService, IHotelService hotelService)
        {
            _popDestinService = popDestinService;
            _regionService = regionService;
            _hotelService = hotelService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.PopDestination)]
        public async Task<IActionResult> Index()
        {
            var data = await _popDestinService.GetAll(new PopularDestinationPaginationModel());
            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.PopDestination)]
        public async Task<IActionResult> IndexAsync(PopularDestinationPaginationModel model)
        {
            var data = await _popDestinService.GetAll(model);
            return PartialView("_partialPopDestinationList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.PopDestination)]
        public async Task<IActionResult> Create(Guid? Id)
        {
            var newGuid = new Guid();
            PopularDestinationDto model = new();
            if (Id.HasValue && Id != new Guid())
                model = await _popDestinService.GetDetail(Id.Value);
            model.CountryList = await _regionService.GetCountriesDropdown("Malaysia", model.CountryId);
            if (model.StateId > 0 && model.CountryId > 0)
                model.StateList = await _regionService.GetStateDropdown(model.CountryId, string.Empty, model.StateId);
            return View(model);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.PopDestination)]
        public async Task<IActionResult> Create([FromForm] PopularDestinationDto model)
        {
            var response = await _popDestinService.AddUpdate(model);
            if (response.Succeeded && response.Data != new Guid())
            {
                if (model.DeletedFile is not null && model.DeletedFile.Any())
                {
                    var data = await _hotelService.DeleteImagesById(model.DeletedFile);
                };

                if (model.Files != null)
                {
                    var imageModel = new FileUploadModel()
                    {
                        FileLocation = $"PopularDestination/{response.Data}",
                        Files = model.Files
                    };

                    var imgUploadResponse = await _hotelService.ImageUpload(imageModel);
                    if (imgUploadResponse.Data != null && imgUploadResponse.Succeeded == true)
                    {
                        var FilesIds = new SaveImageIdsModel()
                        {
                            FileIds = imgUploadResponse.Data,
                            Id = response.Data,
                            FileTypeId = new Guid()
                        };
                        var result = await _hotelService.UpLoadHotelImage(FilesIds);
                    }
                }
            }
            return Json(response);
        }

    }
}
