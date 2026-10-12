using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList;
using hotelBooking.Application.Features.Roles.Command.CreateOrUpdateRole;
using hotelBooking.Application.Features.Roles.Command.UpdateRolePermissions;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading;
using hotelBooking.Application.Features.Roles.Queries.RoleList;
using hotelBooking.Application.Features.Roles.Queries.RoleList.Model;
using System.Security.Cryptography;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using Dapper;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Roles
{
    public class RoleRepository : DbConnector, IRoleRepository
    {
        private RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private RepositoryContext _db;
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;

        public RoleRepository(IConfiguration configuration, RoleManager<ApplicationRole> roleManager, IMapper mapper, RepositoryContext db,
            UserManager<ApplicationUser> userManager, ICurrentUser currentUser) : base(configuration, db)
        {
            _roleManager = roleManager;
            _mapper = mapper;
            _db = db;
            _userManager = userManager;
            _currentUser = currentUser;
        }

        public async Task<IdentityResult> AddRoleAsync(RoleViewDto roleModel)
        {
            var roleExists = await _roleManager.RoleExistsAsync(roleModel.Role);
            if (roleExists)
            {
                var error = new IdentityErrorDescriber().DuplicateRoleName(roleModel.Role);
                return IdentityResult.Failed(error);
            }

            var identityRole = new ApplicationRole(roleModel.Role);
            return await _roleManager.CreateAsync(identityRole);
        }

        public async Task<ApplicationRole> GetRoleAsync(string roleName) => await _roleManager.FindByIdAsync(roleName);

        public async Task<List<RoleDtos>> GetRolesAsync()
        {
            return await _roleManager.Roles.Select(x => new RoleDtos()
            {
                RoleId = x.Id,
                Role = !string.IsNullOrWhiteSpace(x.Name) ? x.Name : ""
            }).ToListAsync();
        }

        public async Task<bool> RoleExistsAsync(string role) => await _roleManager.RoleExistsAsync(role);

        public async Task<IdentityResult> UpdateRoleAsync(UpdateRoleDto roleModel)
        {
            var roleExists = await _roleManager.RoleExistsAsync(roleModel.OldRole);
            if (!roleExists)
            {
                var error = new IdentityErrorDescriber().InvalidRoleName(roleModel.OldRole);
                return IdentityResult.Failed(error);
            }

            roleExists = await _roleManager.RoleExistsAsync(roleModel.NewRole);
            if (roleExists)
            {
                var error = new IdentityErrorDescriber().DuplicateRoleName(roleModel.NewRole);
                return IdentityResult.Failed(error);
            }

            var identityRole = await _roleManager.FindByNameAsync(roleModel.OldRole);
            identityRole.Name = roleModel.NewRole;

            return await _roleManager.UpdateAsync(identityRole);
        }

        public async Task<RolePaginationDto> GetListAsync(RoleListQuery model)
        {
            var data = new RolePaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "*",
                };
                query.Table = "AspNetRoles";
                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Name Like @Keyword)"
                    });
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(Description Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.DataList = ds.Read<RoleListDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<RoleListDto> GetByIdAsync(string roleId)
        {
            var data = _mapper.Map<RoleListDto>(await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == roleId));
            data.Permissions = (_db.RoleClaims.Where(rc => rc.RoleId == data.Id && rc.ClaimType == DefaultClaims.Permission)
                    .Select(rc => rc.ClaimValue!)
                    .ToList());
            return data;
        }

        public async Task<bool> ExistsAsync(string roleName, string? excludeId) => await _roleManager.FindByNameAsync(roleName)
            is ApplicationRole existingRole && existingRole.Id != excludeId;

        public async Task<ResponseModel<string>> CreateOrUpdateAsync(CreateOrUpdateRoleCommand request)
        {
            if (string.IsNullOrEmpty(request.Id))
            {
                // Create a new role.
                var role = new ApplicationRole(request.Name, request.Description, request.IsShowAdminSidebar, request.IsHotelUser);
                var result = await _roleManager.CreateAsync(role);

                if (!result.Succeeded)
                {
                    return new ResponseModel<string>() { Succeeded = false, Message = "Register role failed" };
                }

                return new ResponseModel<string>() { Succeeded = true, Message = string.Format("Role {0} Created.", request.Name) };
            }
            else
            {
                // Update an existing role.
                var role = await _roleManager.FindByIdAsync(request.Id);

                _ = role ?? throw new NotFoundException("Role Not Found");

                role.Name = request.Name;
                role.NormalizedName = request.Name.ToUpperInvariant();
                role.Description = request.Description;
                role.IsShowAdminSidebar = request.IsShowAdminSidebar;
                role.IsHotelUser = request.IsHotelUser;
                role.IsFrontDesk = request.IsFrontDesk;
                var result = await _roleManager.UpdateAsync(role);

                if (!result.Succeeded)
                {
                    return new ResponseModel<string>() { Succeeded = false, Message = "Update role failed" };
                    throw new InternalServerException(401, "");
                }
                return new ResponseModel<string>() { Succeeded = true, Message = string.Format("Role {0} Updated.", role.Name) };
            }
        }

        public async Task<ResponseModel<string>> DeleteAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            _ = role ?? throw new NotFoundException("Role Not Found");

            if (RolesSeederConstants.IsDefault(role.Name!))
                return new ResponseModel<string>() { Succeeded = false, Message = string.Format("Not allowed to delete {0} Role.", role.Name) };


            if ((await _userManager.GetUsersInRoleAsync(role.Name!)).Count > 0)
                return new ResponseModel<string>() { Succeeded = false, Message = string.Format("Not allowed to delete {0} Role as it is being used.", role.Name) };

            await _roleManager.DeleteAsync(role);
            return new ResponseModel<string>() { Succeeded = true, Message = string.Format("Role {0} Deleted.", role.Name) };
        }

        public async Task<ResponseModel<string>> UpdatePermissionsAsync(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(request.RoleId);
            _ = role ?? throw new NotFoundException("Role Not Found");
            if (role.Name == RolesSeederConstants.Admin)
            {
                return new ResponseModel<string>() { Succeeded = false, Message = "Not allowed to modify Permissions for this Role." };
            }

            var currentClaims = await _roleManager.GetClaimsAsync(role);

            // Remove permissions that were previously selected
            foreach (var claim in currentClaims.Where(c => !request.Permissions.Any(p => p == c.Value)))
            {
                var removeResult = await _roleManager.RemoveClaimAsync(role, claim);
                if (!removeResult.Succeeded)
                {
                    return new ResponseModel<string>() { Succeeded = false, Message = "Update permissions failed." };
                }
            }

            // Add all permissions that were not previously selected
            foreach (string permission in request.Permissions.Where(c => !currentClaims.Any(p => p.Value == c)))
            {
                if (!string.IsNullOrEmpty(permission))
                {
                    _db.RoleClaims.Add(new ApplicationRoleClaim
                    {
                        RoleId = role.Id,
                        ClaimType = DefaultClaims.Permission,
                        ClaimValue = permission,
                        CreatedBy = _currentUser.GetUserId().ToString()
                    });
                    await _db.SaveChangesAsync(cancellationToken);
                }
            }
            return new ResponseModel<string>() { Succeeded = true, Message = "Permissions Updated" };
        }
    }
}