using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetUserRoles
{
    public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, ResponseModel<List<UserRoleDto>>>
    {
        private readonly IUserService _userService;

        public GetUserRolesQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<ResponseModel<List<UserRoleDto>>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            var data = await _userService.GetRolesAsync(request.UserId, cancellationToken);
            return new ResponseModel<List<UserRoleDto>>()
            {
                Succeeded = true,
                Data = data
            };
        }
    }
}
