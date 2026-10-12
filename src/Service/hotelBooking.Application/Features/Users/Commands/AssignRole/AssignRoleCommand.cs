using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.AssignRole
{
    public class AssignRoleCommand : IRequest<ResponseModel<string>>
    {
        public string userId { get; set; }
        public List<UserRoleDto> UserRoles { get; set; } = new();
    }
}
