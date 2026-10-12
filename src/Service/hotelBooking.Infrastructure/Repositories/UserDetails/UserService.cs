using Dapper;
using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Users.Commands.AssignRole;
using hotelBooking.Application.Features.Users.Queries.GetAssignedHotel;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using hotelBooking.Infrastructure.Common.Caching;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.UserDetails
{
    public class UserService : DbConnector, IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private RepositoryContext _db;
        private readonly ICacheService _cache;
        private readonly ICacheKeyService _cacheKeys;
        public UserService(IConfiguration configuration, UserManager<ApplicationUser> userManager, ICacheService cache, ICacheKeyService cacheKeys,
        RoleManager<ApplicationRole> roleManager, RepositoryContext db) : base(configuration, db)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
            _cache = cache;
            _cacheKeys = cacheKeys;
        }

        public async Task<List<string>> GetPermissionsAsync(string userId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);

            _ = user ?? throw new UnauthorizedException("Authentication Failed.");

            var userRoles = await _userManager.GetRolesAsync(user);
            var permissions = new List<string>();
            foreach (var role in await _roleManager.Roles
                .Where(r => userRoles.Contains(r.Name!))
                .ToListAsync(cancellationToken))
            {
                permissions.AddRange(await _db.RoleClaims
                    .Where(rc => rc.RoleId == role.Id && rc.ClaimType == DefaultClaims.Permission)
                    .Select(rc => rc.ClaimValue!)
                    .ToListAsync(cancellationToken));
            }

            return permissions.Distinct().ToList();
        }

        public async Task<bool> HasPermissionAsync(string userId, string permission, CancellationToken cancellationToken)
        {
            var permissions = await _cache.GetOrSetAsync(
                _cacheKeys.GetCacheKey(DefaultClaims.Permission, userId, true),
                () => GetPermissionsAsync(userId, cancellationToken),
                cancellationToken: cancellationToken);

            return permissions?.Contains(permission) ?? false;
        }

        public async Task<List<UserRoleDto>> GetRolesAsync(string userId, CancellationToken cancellationToken)
        {
            var userRoles = new List<UserRoleDto>();

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) throw new NotFoundException("User Not Found.");
            var roles = await _roleManager.Roles.AsNoTracking().ToListAsync(cancellationToken);
            if (roles is null) throw new NotFoundException("Roles Not Found.");
            foreach (var role in roles)
            {
                userRoles.Add(new UserRoleDto
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    Enabled = await _userManager.IsInRoleAsync(user, role.Name!)
                });
            }
            return userRoles;
        }

        public async Task<ResponseModel<string>> AssignRolesAsync(AssignRoleCommand command)
        {
            ArgumentNullException.ThrowIfNull(command.UserRoles, nameof(command.UserRoles));

            var user = await _userManager.Users.Where(u => u.Id == command.userId).FirstOrDefaultAsync();

            _ = user ?? throw new NotFoundException("User Not Found.");

            foreach (var userRole in command.UserRoles)
            {
                // Check if Role Exists
                if (await _roleManager.FindByNameAsync(userRole.RoleName!) is not null)
                {
                    if (userRole.Enabled)
                    {
                        if (!await _userManager.IsInRoleAsync(user, userRole.RoleName!))
                            await _userManager.AddToRoleAsync(user, userRole.RoleName!);
                    }
                    else
                        await _userManager.RemoveFromRoleAsync(user, userRole.RoleName!);
                }
            }
            return new ResponseModel<string>() { Message = "User Roles Updated Successfully.", Succeeded = true };
        }

        public async Task<List<ParentDropdownModel>> GetHotelAsync(GetAssignedHotelQuery query)
        {
            try
            {
                string _query = @$"SELECT HotelDetailsId as Id,hd.Name From Users.Hotel uh join Hotel.HotelDetails hd on uh.HotelDetailsId = hd.Id 
                                    WHERE AspNetUserId = '{query.userId}'";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(_query, commandType: CommandType.Text);
                return ds.Read<ParentDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }
    }
}
