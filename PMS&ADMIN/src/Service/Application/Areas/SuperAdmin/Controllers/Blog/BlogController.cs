using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Blog;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Blog;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.TourGuide.TourModel;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Blog
{
    public class BlogController : SuperAdminBaseController
    {
        private readonly IBlogService _blogService;
        private readonly IHotelService _hotelService;

        public BlogController(IBlogService blogService, IHotelService hotelService)
        {
            _blogService = blogService;
            _hotelService = hotelService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.Blog)]
        public async Task<IActionResult> Index()
        {
            var data = await _blogService.GetAll(new BlogPaginationModel());
            return View(data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.Blog)]
        public async Task<IActionResult> IndexAsync(BlogPaginationModel model)
        {
            var data = await _blogService.GetAll(model);
            return PartialView("_partialBlogList", data);
        }

        [HasPermission(DefaultActions.Create, DefaultResource.Blog)]
        public async Task<IActionResult> Create()
        {
            var model = new BlogCreateUpdateModel();
            return View(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.View, DefaultResource.Blog)]
        public async Task<IActionResult> Create(BlogCreateUpdateModel model)
        {
            model.Content = string.Empty;
            Guid Id = (await _blogService.CreateUpdate(model)).Data;
            var content = new TourContentModel();
            content.Id = Id;
            List<IFormFile> files = new List<IFormFile>();
            files.Add(model.FormImages);
            var imageModel = new FileUploadModel()
            {
                FileLocation = $"Blog/{Id}",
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

        [HasPermission(DefaultActions.View, DefaultResource.Blog)]
        public async Task<IActionResult> ViewContent(Guid Id)
        {
            var model = await _blogService.GetDetail(Id);
            return PartialView(model);
        }

        [HasPermission(DefaultActions.Update, DefaultResource.Blog)]
        public async Task<IActionResult> UpdateContent(Guid Id)
        {
            var model = await _blogService.GetDetail(Id);
            return View(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.Blog)]
        public async Task<IActionResult> SaveContent(TourContentModel model)
        {
            await _blogService.SaveContent(model);
            return Redirect("Index");
        }

        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Edit(Guid Id)
        {
            var model = await _blogService.GetDetail(Id);
            return PartialView(model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.TourGuide)]
        public async Task<IActionResult> Edit(BlogCreateUpdateModel model)
        {
            if (model.FormImages != null && model.FormImages.Length > 0)
            {
                foreach (var image in model.ImageList)
                    await _blogService.DeleteFile(image.FileMappingId);
                List<IFormFile> files = new List<IFormFile>();
                files.Add(model.FormImages);
                var imageModel = new FileUploadModel()
                {
                    FileLocation = $"Blog/{model.Id}",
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
            await _blogService.CreateUpdate(model);
            return RedirectToAction("Index");
        }

    }
}
