using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetUserRoles
{
    public class GetUserRolesQuery : IRequest<ResponseModel<List<UserRoleDto>>>
    {
        public string UserId { get; set; }
    }
}
