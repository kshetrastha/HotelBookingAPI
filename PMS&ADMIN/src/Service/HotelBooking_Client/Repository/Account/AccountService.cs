using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Models.Account;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.UserModels;

namespace HotelBooking_Client.Repository.Account
{
    public class AccountService : IAccountService
    {
        IClientService _clientService;
        public AccountService(IClientService clientService)
        {
            _clientService = clientService;
        }
        public async Task GetToken(LoginModel model)
        {
            model.IsFromAdmin = false;
            await _clientService.GetTokenAsync("Account/Token", model);
        }

        public async Task<ResponseModel<UserDetailsDtos>> GetUserDetail()
        {
            return await _clientService.GetAsync<ResponseModel<UserDetailsDtos>>("UserRegister/GetUserDetail");
        }

        public async Task<ResponseModel<string>> Register(UserCreateModel model)
        {
            return await _clientService.PostAsync<ResponseModel<string>>("UserRegister/Register", model);
        }

        public async Task<UserDetailsDtos> UpdateUsers(UserDetailsDtos model)
        {
            return await _clientService.PutAsync<UserDetailsDtos>("UserRegister/update", model);
        }
    }
}
