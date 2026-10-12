using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Authentication;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Users.Commands.UpdateUserDetails;
using hotelBooking.Application.Features.Users.Queries.GetUserDetailById;
using hotelBooking.Application.Models.Users;
using hotelBooking.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Authorization
{
    public class UserProfileController : BaseController
    {
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly IMapper _mapper;

        public UserProfileController(IAuthenticationRepository authenticationRepository, IMapper mapper)
        {
            _authenticationRepository = authenticationRepository;
            _mapper = mapper;
        }

        [HttpGet("Detail")]
        [Authorize]
        public async Task<IActionResult> Detail([FromQuery] GetDetailByIdQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [Authorize]
        public async Task<ResponseModel<string>> Update([FromBody] UserUpdateModel model)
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
    }
}
