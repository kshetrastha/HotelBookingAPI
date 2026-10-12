using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Authorization;
using Application.Models.Users;
using Application.Models.Users.ChangePassword;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Authorization
{
    public class UserController : SuperAdminBaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.User)]

        public async Task<IActionResult> Index()
        {
            var model = await _userService.GetList(new UserPaginationModel());
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(UserPaginationModel model)
        {
            model = await _userService.GetList(model);
            return PartialView("_partialUserList", model);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.User)]

        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateUser", new UserCreateModel());
        }

        [HttpPost]
        [HasPermission(DefaultActions.Create, DefaultResource.User)]

        public async Task<IActionResult> Create(UserCreateModel model)
        {
            var data = await _userService.CreateUser(model);
            return Json(data);
        }

        [HasPermission(DefaultActions.Update, DefaultResource.User)]

        public async Task<ActionResult> GetDetail(Guid Id)
        {
            var data = await _userService.GetDetail(Id);
            return PartialView("_partialUpdateUser", data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.User)]
        public async Task<IActionResult> Update(UserUpdateModel model)
        {
            var data = await _userService.UpdateUser(model);
            return Json(data);
        }

        [HttpPost]

        [HasPermission(DefaultActions.Update, DefaultResource.User)]
        public async Task<IActionResult> LockedUser(Guid Id, bool IsLocked = false)
        {
            var model = new UserLockUnlockModel()
            {
                AspNetUserId = Id.ToString(),
                IsLocked = IsLocked
            };
            var data = await _userService.LockedUser(model);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.AssignRole)]

        public async Task<IActionResult> UserRole(Guid userId)
        {
            var data = await _userService.GetRoles(userId);
            return PartialView("_partialUserRole", data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.AssignRole)]

        public async Task<IActionResult> UserRole(UserRoleAddUpdateModel model)
        {
            var response = await _userService.AssignRoles(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.AssignHotel)]

        public async Task<IActionResult> AssignHotel(Guid userId)
        {
            AssignHotelAddUpdateModel model = new();
            model = await _userService.AssignedHotel(userId);
            return PartialView("_partialAssignHotel", model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.AssignHotel)]

        public async Task<IActionResult> AssignHotel(AssignHotelAddUpdateModel model)
        {
            var response = await _userService.AssignHotel(model);
            return Json(response);
        }


        [HasPermission(DefaultActions.Update, DefaultResource.ChangePassword)]
        public async Task<IActionResult> ChangePassword( Guid Id)
        {
            var model = new AgentChangePasswordModel()
            {
                Id = Id.ToString(), 
            };
            return PartialView("_partialPasswordChange", model);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.ChangePassword)]

        public async Task<IActionResult> ChangePassword(AgentChangePasswordModel model)
        {
            var data = await _userService.ChangePassword(model);
            return Json(data);
        }
    }
}
