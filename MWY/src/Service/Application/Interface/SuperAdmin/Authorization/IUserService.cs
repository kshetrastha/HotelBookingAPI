using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.Users;
using Application.Models.Users.ChangePassword;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Authorization
{
    public interface IUserService : ITransientService
    {
        Task<UserPaginationModel> GetList(UserPaginationModel model);
        Task<UserRoleAddUpdateModel> GetRoles(Guid userId);
        Task<ResponseModel<string>> AssignRoles(UserRoleAddUpdateModel model);
        Task<AssignHotelAddUpdateModel> AssignedHotel(Guid userId);
        Task<ResponseModel<string>> AssignHotel(AssignHotelAddUpdateModel model);
        Task<ResponseModel<string>> CreateUser(UserCreateModel model);
        Task<ResponseModel<string>> UpdateUser(UserUpdateModel model);
        Task<UserDetailModel> GetDetail(Guid Id);
        Task<ResponseModel<string>> LockedUser(UserLockUnlockModel model);
        Task<ResponseModel<string>> ChangePassword(AgentChangePasswordModel model);

    }
}
