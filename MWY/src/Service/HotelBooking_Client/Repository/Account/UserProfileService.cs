using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Account;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.UserModels;

namespace HotelBooking_Client.Repository.Account
{
    public class UserProfileService : IUserProfileService
    {
        IClientService _client;
        public UserProfileService(IClientService client)
        {
            _client = client;
        }

        public async Task<UserDetailsModel> GetProfile(string userId)
        {
            var data = await _client.GetAsync<ResponseModel<UserDetailsModel>>($"UserProfile/Detail?Id={userId}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(UserDetailsModel model)
        {
            return await _client.PutAsync<ResponseModel<string>>($"UserProfile/Update", model);
        }

        public async Task UpdateLoyaltyPoint(string userId)
        {
            await _client.UpdateLoyaltyPoint(userId);
        }

    }
}
