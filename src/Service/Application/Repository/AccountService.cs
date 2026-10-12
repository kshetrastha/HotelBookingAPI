using Application.Interface;
using Application.Models.Account;
using Application.Models.Common;
using Application.Models.Users;

namespace Application.Repository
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
            model.IsFromAdmin = true;
            await _clientService.GetTokenAsync("Account/Token", model);
        }

        public async Task<ResponseModel<UserDetailsDtos>> GetUserDetail()
        {
            return await _clientService.GetAsync<ResponseModel<UserDetailsDtos>>("UserRegister/GetUserDetail");
        }

        public async Task<UserDetailsDtos> UpdateUsers(UserDetailsDtos model)
        {
            return await _clientService.PutAsync<UserDetailsDtos>("UserRegister/update", model);
        }
    }
}
