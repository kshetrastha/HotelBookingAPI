using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Account;
using System.Security.Claims;

namespace HotelBooking_Client.Interface
{
    public interface IClientService : ITransientService
    {
        Task<T> GetAsync<T>(string endpoint);
        Task<T> DeleteAsync<T>(string endpoint);
        Task<T> PostAsync<T>(string endpoint, object model);
        Task GetTokenAsync(string endpoint, LoginModel model);
        Task<T> PutAsync<T>(string endpoint, object model);
        Task<ClaimsPrincipal?> Renewtoken(ClaimsPrincipal user);
        Task UpdateLoyaltyPoint(string userId);
    }
}
