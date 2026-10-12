using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.ClientType;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class ClientTypeController : SuperAdminBaseController
    {
        private readonly IClientTypeService _clientTypeService;

        public ClientTypeController(IClientTypeService clientTypeService)
        {
            _clientTypeService = clientTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _clientTypeService.GetAll(new ClientTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(ClientTypePaginationModel model)
        {
            var data = await _clientTypeService.GetAll(model);
            return PartialView("_partialClientTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateClientType", new ClientTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClientTypeCreateModel model)
        {
            var response = await _clientTypeService.Create(model);
            return Json(response);
        }


        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _clientTypeService.GetDetail(Id);
            return PartialView("_partialUpdateClientType", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ClientTypeUpdateModel model)
        {
            var response = await _clientTypeService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _clientTypeService.Delete(Id);
            return Json(data);
        }
    }
}
