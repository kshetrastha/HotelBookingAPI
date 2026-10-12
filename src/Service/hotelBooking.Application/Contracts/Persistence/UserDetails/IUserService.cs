using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Users.Commands.AssignRole;
using hotelBooking.Application.Features.Users.Queries.GetAssignedHotel;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.UserDetails
{
    public interface IUserService
    {
        Task<bool> HasPermissionAsync(string userId, string permission, CancellationToken cancellationToken = default);
        Task<List<UserRoleDto>> GetRolesAsync(string userId, CancellationToken cancellationToken);
        Task<ResponseModel<string>> AssignRolesAsync(AssignRoleCommand command);
        Task<List<ParentDropdownModel>> GetHotelAsync(GetAssignedHotelQuery query);
    }
}
