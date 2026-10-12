using Application.Interface;
using Application.Interface.SuperAdmin.Authorization;
using Application.Models.Common;
using Application.Models.SuperAdmin.Authorization.RoleModel;

namespace Application.Repository.SuperAdmin.Authorization
{
    public class RoleRepository : IRoleService
    {
        private readonly IClientService _client;

        public RoleRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<RoleListDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoleListDto>>($"Roles/GetDetail?RoleId={Id}");
            return data.Data;
        }

        public async Task<RolePaginationModel> GetList(RolePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RolePaginationModel>>($"Roles/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> AddOrUpdate(RoleListDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Roles/Register", model);
            return data;
        }

        public async Task<ResponseModel<string>> UpdatePermission(PermissionUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Roles/UpdatePermissions", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Roles/Delete?Id={Id}");
            return data;
        }
    }
}
