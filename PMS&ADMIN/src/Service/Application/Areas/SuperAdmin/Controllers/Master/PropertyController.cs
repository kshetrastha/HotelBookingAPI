using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.Property;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class PropertyController : SuperAdminBaseController
    {
        private readonly IPropertyService _propertyService;
        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _propertyService.GetAllProperty(new PropertyPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(PropertyPaginationModel model)
        {
            var data = await _propertyService.GetAllProperty(model);
            return PartialView("_partialPropertyList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateProperty", new PropertyCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(PropertyCreateModel model)
        {
            var response = await _propertyService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data =await _propertyService.GetById(Id);
            return PartialView("_partialUpdateProperty", data);
        }

        public async Task<IActionResult>Update(PropertyUpdateModel model)
        {
            var response = await _propertyService.Update(model);    
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _propertyService.Delete(Id);
            return Json(data);
        }
    }
}
