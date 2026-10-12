using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using hotelBooking.Application.Contracts.Persistence.Authentication;
using hotelBooking.Application.Models.Users;
using hotelBooking.Application.Features.Users.Commands.CreateUserDetails;
using hotelBooking.Application.Features.Users.Queries.GetUserList;
using hotelBooking.Application.Features.Users.Queries.GetPaginatedUser;
using hotelBooking.Application.Features.Users.Queries.GetUserDetail;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Exceptions;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using hotelBooking.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using hotelBooking.Application.Features.Users.Commands.UpdateUserDetails;
using hotelBooking.Application.Features.Users.Commands.AssignHotel;
using hotelBooking.Application.Features.Users.Queries.GetUserRoles;
using hotelBooking.Application.Features.Users.Commands.AssignRole;
using hotelBooking.Application.Features.Users.Queries.GetAssignedHotel;
using hotelBooking.Application.Features.Users.Queries.GetUserDetailById;
using hotelBooking.Application.Features.Users.Commands.LockUser;
using hotelBooking.Application.Features.Users.Commands.ChangePassword;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;

namespace hotelBooking.API.Controllers
{
    public class UserRegisterController : BaseController
    {
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly IMapper _mapper;

        public UserRegisterController(IAuthenticationRepository authenticationRepository, IMapper mapper)
        {
            _authenticationRepository = authenticationRepository;
            _mapper = mapper;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> CreateAsync([FromBody] UserRegisterModel model)
        {
            var response = await _authenticationRepository.CreateAsync(model, GetOriginFromRequest());
            if (response.Succeeded && response != null)
            {
                var command = _mapper.Map<CreateUserDetailsCommand>(model);
                command.AspNetUserId = response.Data;
                await Mediator.Send(command);
            }
            return Ok(response);
        }

        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.User)]
        public async Task<IActionResult> Create([FromBody] UserCreateModel model)
        {
            try
            {
                ResponseModel<string> response = new ResponseModel<string>();
                response = await _authenticationRepository.CreateAsync(model, GetOriginFromRequest());
                if (response != null && response.Succeeded)
                {
                    var command = _mapper.Map<CreateUserDetailsCommand>(model);
                    command.AspNetUserId = response.Data;
                    response = await Mediator.Send(command);
                }
                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPut("update")]
        [Authorize]
        [MustHavePermission(DefaultActions.Update, DefaultResource.User)]

        public async Task<ResponseModel<UserDetailsDtos>> UpdateAsync(UserUpdateModel model)
        {
            if (User.GetUserId() is not { } userId || userId == Guid.Empty.ToString())
                throw new InvalidTokenException(407, "User not logged in. Unauthorized.");
            await _authenticationRepository.UpdateAsync(model, userId);

            var command = _mapper.Map<UpdateUserDetailsCommand>(model);

            return await Mediator.Send(command);

        }

        [HttpPut("UpdateUser")]
        [Authorize]
        [MustHavePermission(DefaultActions.Update, DefaultResource.User)]
        public async Task<ResponseModel<string>> UpdateUser([FromBody] UserUpdateModel model)
        {
            if (User.GetUserId() is not { } userId || userId == Guid.Empty.ToString())
                throw new InvalidTokenException(407, "User not logged in. Unauthorized.");
            await _authenticationRepository.UpdateUser(model, model.AspNetUserId);
            var command = _mapper.Map<UpdateUserDetailsCommand>(model);
            await Mediator.Send(command);
            return new ResponseModel<string>
            {
                Succeeded = true,
                Message = "User detail updated successfully",
            };

        }

        [HttpGet("GetDetailById")]
        [MustHavePermission(DefaultActions.View, DefaultResource.User)]
        public async Task<IActionResult> GetDetail([FromQuery] GetDetailByIdQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("LockUser")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.LockedUser)]
        public async Task<IActionResult> LockUser([FromBody] UserLockModelCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetUserDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.User)]
        public async Task<IActionResult> GetUserDetail()
        {
            var response = await Mediator.Send(new GetUserDetailQuery());
            return Ok(response);
        }

        [HttpGet("GetAllUsers")]
        [MustHavePermission(DefaultActions.View, DefaultResource.User)]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await Mediator.Send(new GetUserListQuery()));

        }

        [HttpPost("GetUserList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.User)]
        public async Task<IActionResult> GetUserList([FromBody] GetUserDetailsPaginatedQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetRoles")]
        [MustHavePermission(DefaultActions.View, DefaultResource.AssignRole)]
        public async Task<IActionResult> GetRolesAsync([FromQuery] GetUserRolesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("AssignRole")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.AssignRole)]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetHotel")]
        [MustHavePermission(DefaultActions.View, DefaultResource.AssignHotel)]
        public async Task<IActionResult> GetHotel([FromQuery] GetAssignedHotelQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("AssignHotel")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.AssignHotel)]
        public async Task<IActionResult> AssignHotel([FromBody] AssignHotelCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("ChangePassword")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.ChangePassword)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command )
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
