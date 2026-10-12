using hotelBooking.Shared.EmailModel.Booking;

namespace hotelBooking.Application.Contracts.Infrastructure.Email
{
    public interface IBookingEmailService
    {
        Task BookingConfirmation(BookingEmailModel model);
        Task PackageBookingConfirmation(PackageBookingEmailModel model);
        Task TransferBookingConfirmation(TransferBookingEmailModel model);
        Task<byte[]> Checking();
    }
}
