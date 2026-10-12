using FrontDesk.Models.Account;
using FrontDesk.Models.Common;
using System.Security.Claims;

namespace FrontDesk.Interface.Common;

public interface IClientService : ITransientService
{
    Task<T> GetAsync<T>(string endpoint);
    Task<T> DeleteAsync<T>(string endpoint);
    Task<T> PostAsync<T>(string endpoint, object model);
    //Task<T> PostAsync<T>(string endpoint, FileUploadModel model);
    Task GetTokenAsync(string endpoint, LoginModel model);
    Task<T> PutAsync<T>(string endpoint, object model);
    Task<ClaimsPrincipal?> Renewtoken(ClaimsPrincipal user);
    Task<Guid> SingleUpload(SingleFileUploadModel model);
}
