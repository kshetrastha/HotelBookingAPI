using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.UserBooking;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Loyalty;
using HotelBooking_Client.Models.UserBooking;

namespace HotelBooking_Client.Repository.UserBooking
{
    public class UserBookingService : IUserBookingService
    {
        private readonly IClientService _client;

        public UserBookingService(IClientService client)
        {
            _client = client;
        }

        public async Task<UserBookingPaginationModel> GetList(UserBookingPaginationModel model)
        {
            model.GetCurrentAppData = true;
            var data = await _client.PostAsync<ResponseModel<UserBookingPaginationModel>>("ClientBooking/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<LoyaltyPaginationModel> GetList(LoyaltyPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<LoyaltyPaginationModel>>("ClientBooking/LoyaltyLog", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
    }
}
