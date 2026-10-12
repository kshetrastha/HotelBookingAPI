using Application.Interface.Common;
using Application.Models.SuperAdmin.Booking.UserBooking;

namespace Application.Interface.SuperAdmin.Booking
{
    public interface IBookingService : ITransientService
    {
        Task<UserBookingPaginationModel> GetList(UserBookingPaginationModel model);
        Task<LoyaltyPaginationModel> GetList(LoyaltyPaginationModel model);
        Task<BookingDetailModel> BookingDetail(string Id);
        Task<BookingDetailModel> BookingDetailForTp(string Id);
        Task<PackageBookingDetailDto> PackageBookingDetail(string Id);
    }
}
