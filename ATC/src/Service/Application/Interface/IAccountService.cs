using Application.Interface.Common;
using Application.Models.Account;
using Application.Models.Common;
using Application.Models.Users;
using System.Security.Claims;

namespace Application.Interface
{
    public interface IAccountService : ITransientService
    {
        Task GetToken(LoginModel model);
        Task<ResponseModel<UserDetailsDtos>> GetUserDetail();
        Task<UserDetailsDtos> UpdateUsers(UserDetailsDtos model);
    }
}
