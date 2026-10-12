using Application.Interface.Common;
using Application.Models.Account;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using System.Security.Claims;

namespace Application.Interface
{
    public interface IClientService : ITransientService
    {
        Task<T> GetAsync<T>(string endpoint);
        Task<T> DeleteAsync<T>(string endpoint);
        Task<T> PostAsync<T>(string endpoint, object model);
        Task<T> PostAsync<T>(string endpoint, FileUploadModel model);
        Task<Guid> SingleUpload(SingleFileUploadModel model);
        Task GetTokenAsync(string endpoint, LoginModel model);
        Task<T> PutAsync<T>(string endpoint, object model);
        Task<ClaimsPrincipal?> Renewtoken(ClaimsPrincipal user);

    }
}
