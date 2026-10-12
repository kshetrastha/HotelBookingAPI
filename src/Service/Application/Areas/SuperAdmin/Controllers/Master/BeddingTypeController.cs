using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.BeddingType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class BeddingTypeController : SuperAdminBaseController
    {
        private readonly IBeddingTypeService _beddingTypeService;

        public BeddingTypeController(IBeddingTypeService beddingTypeService)
        {
            _beddingTypeService = beddingTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _beddingTypeService.GetAll(new BeddingTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(BeddingTypePaginationModel model)
        {
            var data = await _beddingTypeService.GetAll(model);
            return PartialView("_partialBeddingTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateBeddingType", new BeddingTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(BeddingTypeCreateModel model)
        {
            var response = await _beddingTypeService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _beddingTypeService.GetById(Id);
            return PartialView("_partialUpdateBeddingType", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BeddingTypeUpdateModel model)
        {
            var response = await _beddingTypeService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _beddingTypeService.Delete(Id);
            return Json(data);
        }
    }
}
