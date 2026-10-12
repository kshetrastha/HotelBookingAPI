using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.PhotoCategory;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class PhotoCategoryController : SuperAdminBaseController
    {
        private readonly IPhotoCategoryService _photoCategoryService;

        public PhotoCategoryController(IPhotoCategoryService photoCategoryService)
        {
            _photoCategoryService = photoCategoryService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _photoCategoryService.GetAll(new PhotoCategoryPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(PhotoCategoryPaginationModel model)
        {
            var data = await _photoCategoryService.GetAll(model);
            return PartialView("_partialPhotoCategoryList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreatePhotoCategory", new PhotoCategoryCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(PhotoCategoryCreateModel model)
        {
            var response = await _photoCategoryService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _photoCategoryService.GetDetail(Id);
            return PartialView("_partialUpdatePhotoCategory", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PhotoCategoryUpdateModel model)
        {
            var response = await _photoCategoryService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _photoCategoryService.Delete(Id);
            return Json(data);
        }
    }
}
