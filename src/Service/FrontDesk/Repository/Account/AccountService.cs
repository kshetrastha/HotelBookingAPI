using FrontDesk.Interface.Account;
using FrontDesk.Interface.Common;
using FrontDesk.Models.Account;

namespace FrontDesk.Repository.Account;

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
}
