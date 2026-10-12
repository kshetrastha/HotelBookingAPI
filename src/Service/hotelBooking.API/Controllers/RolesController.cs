using hotelBooking.Application.Contracts.Persistence.Roles;
using hotelBooking.Application.Features.Roles.Command.CreateOrUpdateRole;
using hotelBooking.Application.Features.Roles.Command.DeleteRole;
using hotelBooking.Application.Features.Roles.Command.UpdateRolePermissions;
using hotelBooking.Application.Features.Roles.Queries.RoleDetail;
using hotelBooking.Application.Features.Roles.Queries.RoleList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : BaseController
    {
        private IRoleRepository _roleService;
        private readonly ILogger<RolesController> _logger;

        public RolesController(IRoleRepository roleRepository, ILogger<RolesController> logger)
        {
            _logger = logger;
            _roleService = roleRepository;
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] RoleListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Roles)]
        public async Task<IActionResult> GetDetail([FromQuery] RoleDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("Register")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Roles)]
        public async Task<IActionResult> Register([FromBody] CreateOrUpdateRoleCommand request)
        {
            return Ok(await Mediator.Send(request));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Roles)]
        public async Task<IActionResult> DeleteAsync([FromQuery] DeleteRoleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdatePermissions")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Roles)]
        public async Task<IActionResult> UpdatePermissions([FromBody] UpdateRolePermissionsCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        //#region Create Roles
        //[HttpPost("CreateRole")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ResponseModel<string>))]
        //public async Task<IActionResult> CreateRole(RoleViewDto model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return Error(new string[] { "Unknown error occured. Please try again later!" }, null);
        //        }
        //        IdentityResult result = await _roleService.AddRoleAsync(model);
        //        if (!result.Succeeded)
        //        {
        //            string[] errorArray = result.Errors.Select(x => x.Description).ToArray();
        //            return Error(errorArray, null);
        //        }
        //        var role = await _roleService.GetRoleAsync(model.Role);
        //        return Success(role, $"Role '{model.Role}' created successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
        //#endregion

        //#region Update Role
        //[HttpPut("UpdateRole")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ResponseModel<string>))]
        //public async Task<IActionResult> UpdateRole(UpdateRoleDto model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return Error(new string[] { "Unknown error occured. Please try again later!" }, null);
        //        }

        //        IdentityResult result = await _roleService.UpdateRoleAsync(model);
        //        if (!result.Succeeded)
        //        {
        //            string[] errorArray = result.Errors.Select(x => x.Description).ToArray();
        //            return Error(errorArray, null);
        //        }

        //        var role = await _roleService.GetRoleAsync(model.NewRole);

        //        return Success(role, $"Role '{model.OldRole}' updated successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }

        //}
        //#endregion

    }
}
