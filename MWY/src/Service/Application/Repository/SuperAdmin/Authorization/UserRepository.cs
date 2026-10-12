using Application.Interface;
using Application.Interface.SuperAdmin.Authorization;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.Users;
using Application.Models.Users.ChangePassword;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace Application.Repository.SuperAdmin.Authorization
{
    public class UserRepository : IUserService
    {
        private readonly IClientService _client;

        public UserRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<AssignHotelAddUpdateModel> AssignedHotel(Guid userId)
        {
            AssignHotelAddUpdateModel model = new();
            var data = (await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"UserRegister/GetHotel?userId={userId}"));
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString(), Selected = true }).ToList();
            selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Hotel" });
            model.HotelList = selectListItem;
            model.HotelId = data.Data.Select(x => x.Id).ToList();
            model.userId = userId;
            return model;
        }

        public async Task<ResponseModel<string>> AssignHotel(AssignHotelAddUpdateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("UserRegister/AssignHotel", model);
            return data;
        }

        public async Task<ResponseModel<string>> AssignRoles(UserRoleAddUpdateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("UserRegister/AssignRole", model);
            return data;
        }

        public async Task<UserPaginationModel> GetList(UserPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<UserPaginationModel>>("UserRegister/GetUserList", model);
            if (data.Succeeded)
                return data.Data;
            return model;
        }

        public async Task<UserRoleAddUpdateModel> GetRoles(Guid userId)
        {
            UserRoleAddUpdateModel model = new();
            model.userId = userId;
            model.UserRoles = (await _client.GetAsync<ResponseModel<List<UserRoleDto>>>($"UserRegister/GetRoles?UserId={userId}")).Data;
            return model;
        }

        public async Task<ResponseModel<string>> CreateUser(UserCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("UserRegister/Create", model);
            return data;
        }
        public async Task<UserDetailModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<UserDetailModel>>($"UserRegister/GetDetailById?Id={Id}");
            return data.Data;
        } 
        public async Task<ResponseModel<string>> UpdateUser(UserUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("UserRegister/UpdateUser", model);
            return data;
        }
        public async Task<ResponseModel<string>> LockedUser(UserLockUnlockModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("UserRegister/LockUser",model);
            return data;
        }  
        public async Task<ResponseModel<string>> ChangePassword(AgentChangePasswordModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("UserRegister/ChangePassword", model);
            return data;
        }
    }
}
