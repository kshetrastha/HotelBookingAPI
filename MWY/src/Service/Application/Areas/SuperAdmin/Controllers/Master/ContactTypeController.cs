using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.ContactType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class ContactTypeController : SuperAdminBaseController
    {
        private readonly IContactTypeService _contactTypeService;
        public ContactTypeController(IContactTypeService contactTypeService)
        {
            _contactTypeService = contactTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _contactTypeService.GetAllContactType(new ContactTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(ContactTypePaginationModel model)
        {
            var data = await _contactTypeService.GetAllContactType(model);
            return PartialView("_partialContactTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateContactType", new ContactTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ContactTypeCreateModel model)
        {
            var response = await _contactTypeService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _contactTypeService.GetById(Id);
            return PartialView("_partialUpdateContactType", data);
        }

        public async Task<IActionResult> Update(ContactTypeUpdateModel model)
        {

            var data = await _contactTypeService.Update(model);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _contactTypeService.Delete(Id);
            return Json(data);
        }

    }
}
