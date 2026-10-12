using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Account;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.UserModels;

namespace HotelBooking_Client.Interface.Account
{
    public interface IAccountService : ITransientService
    {
        Task GetToken(LoginModel model);
        Task<ResponseModel<UserDetailsDtos>> GetUserDetail();
        Task<UserDetailsDtos> UpdateUsers(UserDetailsDtos model);
        Task<ResponseModel<string>> Register(UserCreateModel model);
    }
}
