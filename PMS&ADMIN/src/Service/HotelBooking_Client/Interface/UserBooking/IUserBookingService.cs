using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Loyalty;
using HotelBooking_Client.Models.UserBooking;

namespace HotelBooking_Client.Interface.UserBooking
{
    public interface IUserBookingService : ITransientService
    {
        Task<UserBookingPaginationModel> GetList(UserBookingPaginationModel model);
        Task<LoyaltyPaginationModel> GetList(LoyaltyPaginationModel model);

    }
}
