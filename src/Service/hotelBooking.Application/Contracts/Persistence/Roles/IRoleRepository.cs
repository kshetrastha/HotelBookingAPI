using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Roles.Command.CreateOrUpdateRole;
using hotelBooking.Application.Features.Roles.Command.UpdateRolePermissions;
using hotelBooking.Application.Features.Roles.Queries.RoleList;
using hotelBooking.Application.Features.Roles.Queries.RoleList.Model;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace hotelBooking.Application.Contracts.Persistence.Roles
{
    public interface IRoleRepository
    {
        Task<List<RoleDtos>> GetRolesAsync();

        Task<bool> RoleExistsAsync(string role);

        Task<ApplicationRole> GetRoleAsync(string roleName);

        Task<IdentityResult> AddRoleAsync(RoleViewDto roleModel);

        Task<IdentityResult> UpdateRoleAsync(UpdateRoleDto roleModel);

        Task<RolePaginationDto> GetListAsync(RoleListQuery model);
        Task<RoleListDto> GetByIdAsync(string roleId);
        Task<bool> ExistsAsync(string roleName, string? excludeId);
        Task<ResponseModel<string>> CreateOrUpdateAsync(CreateOrUpdateRoleCommand request);
        Task<ResponseModel<string>> DeleteAsync(string id);
        Task<ResponseModel<string>> UpdatePermissionsAsync(UpdateRolePermissionsCommand request, CancellationToken cancellationToken);
    }
}
