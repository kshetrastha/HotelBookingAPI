using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Authorization.RoleModel;

namespace Application.Interface.SuperAdmin.Authorization
{
    public interface IRoleService : ITransientService
    {
        Task<RolePaginationModel> GetList(RolePaginationModel model);
        Task<RoleListDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> AddOrUpdate(RoleListDto model);
        Task<ResponseModel<string>> UpdatePermission(PermissionUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);

    }
}
