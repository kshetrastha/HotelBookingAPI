using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Authorization;
using hotelBooking.Shared.Enumerations.DynamicPages;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace hotelBooking.Infrastructure.Persistence.Initialization
{
    internal class ApplicationDbSeeder
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepositoryManager _repository;

        public ApplicationDbSeeder(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IRepositoryManager repository)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _repository = repository;
        }

        public async Task SeedDatabaseAsync(RepositoryContext dbContext, CancellationToken cancellationToken)
        {
            await SeedRolesAsync(dbContext);
            await SeedAdminUserAsync();
            await SeedClientUserAsync();
            await SeedHotelChain(dbContext);
            await SeedGlobalSetting(dbContext);
            await SeedDynamicPages(dbContext);
            await SeedPriceField(dbContext);
        }

        private async Task SeedRolesAsync(RepositoryContext dbContext)
        {
            foreach (string roleName in RolesSeederConstants.DefaultRoles)
            {
                if (await _roleManager.Roles.SingleOrDefaultAsync(r => r.Name == roleName)
                    is not ApplicationRole role)
                {
                    // Create the role
                    role = new ApplicationRole(roleName, $"Role for {roleName}");
                    await _roleManager.CreateAsync(role);
                }
                if (roleName == RolesSeederConstants.Hotel)
                {
                    role.IsHotelUser = true;
                }
                if (roleName == RolesSeederConstants.Admin)
                {
                    role.IsShowAdminSidebar = true;
                    await AssignPermissionsToRoleAsync(dbContext, DefaultPermissions.All, role);
                }

            }
        }

        private async Task AssignPermissionsToRoleAsync(RepositoryContext dbContext, IReadOnlyList<DefaultPermission> permissions, ApplicationRole role)
        {
            var currentClaims = await _roleManager.GetClaimsAsync(role);
            foreach (var permission in permissions)
            {
                if (!currentClaims.Any(c => c.Type == DefaultClaims.Permission && c.Value == permission.Name))
                {
                    dbContext.RoleClaims.Add(new ApplicationRoleClaim
                    {
                        RoleId = role.Id,
                        ClaimType = DefaultClaims.Permission,
                        ClaimValue = permission.Name,
                        CreatedBy = "ApplicationDbSeeder",
                        CreatedOn = DateTime.UtcNow,
                    });
                    await dbContext.SaveChangesAsync();
                }
            }
        }

        private async Task SeedAdminUserAsync()
        {

            try
            {
                var roleSuperAdmin = await _userManager.FindByNameAsync("Admin");
                if (roleSuperAdmin == null)
                {
                    roleSuperAdmin = new()
                    {
                        FirstName = "Admin",
                        LastName = "Admin",
                        Organization = "Dream Net",
                        UserName = "admin",
                        Email = "admin@yopmail.com",
                        IsActive = true,
                        EmailConfirmed = true,
                        PhoneNumber = "9856312145748",
                        IsSuperAdmin = true,
                        UserType = Shared.Enumerations.UserType.Admin
                    };
                    var password = new PasswordHasher<ApplicationUser>();
                    roleSuperAdmin.PasswordHash = password.HashPassword(roleSuperAdmin, "Admin@123");
                    await _userManager.CreateAsync(roleSuperAdmin);
                    var userDetail = new UserDetail()
                    {
                        FirstName = "Admin",
                        LastName = "Admin",
                        UserName = "admin",
                        Email = "admin@yopmail.com",
                        IsActive = true,
                        AspNetUserId = roleSuperAdmin.Id
                    };
                    _repository.userDetailsRepository.Create(userDetail);
                    await _repository.SaveAsync();
                }
                // Assign role to user
                if (!await _userManager.IsInRoleAsync(roleSuperAdmin, RolesSeederConstants.Admin))
                {
                    await _userManager.AddToRoleAsync(roleSuperAdmin, RolesSeederConstants.Admin);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task SeedClientUserAsync()
        {

            try
            {
                var clientUser = await _userManager.FindByNameAsync("Client");
                if (clientUser == null)
                {
                    clientUser = new()
                    {
                        FirstName = "Client",
                        LastName = "Client",
                        Organization = "Dream Net",
                        UserName = "client",
                        Email = "Client@yopmail.com",
                        IsActive = true,
                        EmailConfirmed = true,
                        PhoneNumber = "9856312145748",
                        IsSuperAdmin = true,
                        UserType = Shared.Enumerations.UserType.Client
                    };
                    var password = new PasswordHasher<ApplicationUser>();
                    clientUser.PasswordHash = password.HashPassword(clientUser, "Client@123");
                    await _userManager.CreateAsync(clientUser);
                    var userDetail = new UserDetail()
                    {
                        FirstName = "Client",
                        LastName = "Client",
                        UserName = "client",
                        Email = "Client@yopmail.com",
                        IsActive = true,
                        AspNetUserId = clientUser.Id
                    };
                    _repository.userDetailsRepository.Create(userDetail);
                    await _repository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task SeedHotelChain(RepositoryContext dbContext)
        {
            var existingData = await dbContext.HotelChain.Where(x => x.IsIndependent).FirstOrDefaultAsync();
            if (existingData is null)
            {
                dbContext.HotelChain.Add(new HotelChain
                {
                    Name = "Independent Hotel",
                    IsIndependent = true,
                    IsActive = true,
                    CreatedBy = Guid.Empty,
                });
                await dbContext.SaveChangesAsync();
            }
        }

        private async Task SeedGlobalSetting(RepositoryContext dbContext)
        {
            var globalEnumList = Enum.GetValues<GlobalSettingEnum>().ToList();

            foreach (var item in globalEnumList)
            {
                var existingData = await dbContext.GlobalSetting.Where(x => x.SettingType == item).FirstOrDefaultAsync();
                if (existingData is null)
                {
                    dbContext.GlobalSetting.Add(new GlobalSetting
                    {
                        SettingType = item,
                        Value = item.GetDisplayDescription(),
                        IsActive = true,
                        CreatedBy = Guid.Empty,
                    });

                    await dbContext.SaveChangesAsync();
                }

            }
        }

        private async Task SeedDynamicPages(RepositoryContext dbContext)
        {
            var globalEnumList = Enum.GetValues<DynamicPage>().ToList();

            foreach (var item in globalEnumList)
            {
                var existingData = await dbContext.DynamicPage.Where(x => x.SettingType == item).FirstOrDefaultAsync();
                if (existingData is null)
                {
                    dbContext.DynamicPage.Add(new Domain.Entities.DynamicPages.DatabaseModel.DynamicPage
                    {
                        SettingType = item,
                        SettingTypeDescription = item.GetDisplayDescription(),
                        Description = string.Empty,
                        IsActive = true,
                        CreatedBy = Guid.Empty,
                    });
                    await dbContext.SaveChangesAsync();
                }
            }
        }

        private async Task SeedPriceField(RepositoryContext dbContext)
        {

            var existingData = await dbContext.MasterPriceField.FirstOrDefaultAsync();
            if (existingData is null)
            {
                var ListPriceField = new List<MasterPriceField>()
                {
                    new MasterPriceField(){Name = "SGL", Order =1, IsActive = true, CreatedBy = Guid.Empty},
                    new MasterPriceField(){Name = "TWN", Order =2,IsActive = true, CreatedBy = Guid.Empty},
                    new MasterPriceField(){Name = "TRP", Order =3,IsActive = true, CreatedBy = Guid.Empty},
                    new MasterPriceField(){Name = "Quad", Order =4,IsActive = true, CreatedBy = Guid.Empty},
                    new MasterPriceField(){Name = "Child With Bed", Order =5,IsActive = true, CreatedBy = Guid.Empty},
                    new MasterPriceField(){Name = "Child No Bed", Order =6,IsActive = true, CreatedBy = Guid.Empty},
                };
                await dbContext.MasterPriceField.AddRangeAsync(ListPriceField);
                await dbContext.SaveChangesAsync();
            }

        }
    }
}
