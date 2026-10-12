using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Constants;
using Application.Interface.SuperAdmin.Authorization;
using Application.Models.SuperAdmin.Authorization.RoleModel;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Authorization
{
    public class RoleController : SuperAdminBaseController
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _roleService.GetList(new RolePaginationModel());
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(RolePaginationModel model)
        {
            var data = await _roleService.GetList(model);
            return PartialView("_partialRoleList", data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View("_partialCreateRole", new RoleListDto());
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid RoleId)
        {
            RoleUpdateModel model = new();
            model.Action = typeof(DefaultActions).GetFields().Select(f => f.GetValue(null).ToString()).ToList();
            model.Resource = typeof(DefaultResource).GetFields().Select(f => f.GetValue(null).ToString()).ToList();
            model.ResourceDescriptions = model.Resource.ToDictionary(
                                         resourceName => resourceName,
                                         resourceName => DefaultResource.GetDescription(resourceName)
                                        );
            model.Detail = await _roleService.GetDetail(RoleId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Permission(Guid RoleId)
        {
            RoleUpdateModel model = new();
            model.Action = typeof(DefaultActions).GetFields().Select(f => f.GetValue(null).ToString()).ToList();
            model.Resource = typeof(DefaultResource).GetFields().Select(f => f.GetValue(null).ToString()).ToList();
            model.ResourceDescriptions = model.Resource.ToDictionary(
                                       resourceName => resourceName,
                                       resourceName => DefaultResource.GetDescription(resourceName)
                                      );
            model.Detail = await _roleService.GetDetail(RoleId);
            return PartialView("_partialPermissionUpdate", model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoleListDto model)
        {
            var response = await _roleService.AddOrUpdate(model);
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePermission(PermissionUpdateModel model)
        {
            var response = await _roleService.UpdatePermission(model);
            return Json(response);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _roleService.Delete(Id);
            return Json(data);
        }
    }
}
