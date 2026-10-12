using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.TourAndGuide;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.TourGuide.TourModel;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Tour
{
    public class TourController : SuperAdminBaseController
    {
        private readonly ITourService _tourService;
        private readonly IHotelService _hotelService;

        public TourController(ITourService tourService, IHotelService hotelService)
        {
            _tourService = tourService;
            _hotelService = hotelService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.TourGuide)]
        public async Task<IActionResult> Index()
        {
            var data = await _tourService.GetAll(new TourPaginationModel());
            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.TourGuide)]
        public async Task<IActionResult> IndexAsync(TourPaginationModel model)
        {
            var data = await _tourService.GetAll(model);
            return PartialView("_partialTourList", data);
        }

        [HasPermission(DefaultActions.Create, DefaultResource.TourGuide)]
        public async Task<IActionResult> Create(Guid? Id)
        {
            var model = new TourCreateUpdateModel();
            if (Id != null && Id != Guid.Empty)
                model = await _tourService.GetDetail(Id.Value);
            return View(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.TourGuide)]
        public async Task<IActionResult> Create(TourCreateUpdateModel model)
        {
            var data = await _tourService.Create(model);
            var content = new TourContentModel();
            Guid Id = new Guid(data.Data);
            content.Id = Id;
            List<IFormFile> files = new List<IFormFile>();
            files.Add(model.FormImages);
            var imageModel = new FileUploadModel()
            {
                FileLocation = $"Tours/{Id}",
                Files = files
            };
            //file detail ko id auxa
            var response = await _hotelService.ImageUpload(imageModel);
            if (response.Data != null && response.Succeeded == true)
            {
                var FilesIds = new SaveImageIdsModel()
                {
                    FileIds = response.Data,
                    Id = Id,
                    FileTypeId = new Guid()
                };
                var result = await _hotelService.UpLoadHotelImage(FilesIds);
            }
            return RedirectToAction("UpdateContent", new { id = content.Id });
        }

        [HasPermission(DefaultActions.View, DefaultResource.TourGuide)]
        public async Task<IActionResult> ViewContent(Guid Id)
        {
            var model = await _tourService.GetDetail(Id);
            return PartialView(model);
        }

        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> UpdateContent(Guid Id)
        {
            var model = await _tourService.GetDetail(Id);
            return View(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> SaveContent(TourContentModel model)
        {
            await _tourService.SaveContent(model);
            return Redirect("Index");
        }

        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Edit(Guid Id)
        {
            var model = await _tourService.GetDetail(Id);
            return PartialView(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Edit(TourCreateUpdateModel model)
        {
            if (model.FormImages != null && model.FormImages.Length > 0)
            {
                await _tourService.DeleteFile(model.FileMappingId);
                List<IFormFile> files = new List<IFormFile>();
                files.Add(model.FormImages);
                var imageModel = new FileUploadModel()
                {
                    FileLocation = $"Tours/{model.Id}",
                    Files = files
                };
                //file detail ko id auxa
                var response = await _hotelService.ImageUpload(imageModel);
                if (response.Data != null && response.Succeeded == true)
                {
                    var FilesIds = new SaveImageIdsModel()
                    {
                        FileIds = response.Data,
                        Id = model.Id,
                        FileTypeId = new Guid()
                    };
                    var result = await _hotelService.UpLoadHotelImage(FilesIds);
                }
            }
            await _tourService.Edit(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult LoadSnippets()
        {
            return PartialView("_partialSnippets");
        }
    }
}
