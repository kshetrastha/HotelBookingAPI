using FrontDesk.Interface.Common;
using FrontDesk.Models.Account;

namespace FrontDesk.Interface.Account;

public interface IAccountService : ITransientService
{
    Task GetToken(LoginModel model);
}
