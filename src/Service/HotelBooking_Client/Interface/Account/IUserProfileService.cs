using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.UserModels;

namespace HotelBooking_Client.Interface.Account
{
    public interface IUserProfileService : ITransientService
    {
        Task<UserDetailsModel> GetProfile(string userId);
        Task UpdateLoyaltyPoint(string userId);
        Task<ResponseModel<string>> Update(UserDetailsModel model);
    }
}
