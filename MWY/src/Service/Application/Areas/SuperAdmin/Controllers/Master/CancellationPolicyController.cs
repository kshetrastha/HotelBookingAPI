using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.CancellationMaster;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class CancellationPolicyController : SuperAdminBaseController
    {
        private readonly ICancellationPolicyService _cancellationPolicyService;

        public CancellationPolicyController(ICancellationPolicyService cancellationPolicyService)
        {
            _cancellationPolicyService = cancellationPolicyService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _cancellationPolicyService.GetList(new CancellationPolicyPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(CancellationPolicyPaginationModel model)
        {
            var data = await _cancellationPolicyService.GetList(model);
            return PartialView("_partialcancellationPolicyList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateCancellationPolicy", new CancellationPolicyCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CancellationPolicyCreateModel model)
        {
            var response = await _cancellationPolicyService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _cancellationPolicyService.GetById(Id);
            return PartialView("_partialUpdateCancellationPolicy", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CancellationPolicyUpdateModel model)
        {
            var response = await _cancellationPolicyService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _cancellationPolicyService.Delete(Id);
            return Json(data);
        }
    }
}
