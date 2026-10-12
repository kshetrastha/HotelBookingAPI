namespace hotelBooking.Application.Contracts.Infrastructure.Common
{
    public interface IUtilitiesService
    {
        string GenerateBookingNumber(string prefix);
    }
}
