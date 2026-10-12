using HotelBooking_Client.Models.IPAPI;

namespace HotelBooking_Client.Interface.IpAPI
{
    public interface IGeoLocationService
    {
        Task<IpApiResponse> GetLocationAsync(string ipAddress);
    }
}
