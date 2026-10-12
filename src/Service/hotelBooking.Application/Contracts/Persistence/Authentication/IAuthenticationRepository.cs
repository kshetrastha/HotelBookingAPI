using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Models.Authentication;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Authentication
{
    public interface IAuthenticationRepository
    {
        Task<ResponseModel<TokenResponseModel>> GenerateTokenAsync(LoginModel model);
        Task<ResponseModel<TokenResponseModel>> RefreshTokenAsync(RefreshTokenRequest request);
        Task<ResponseModel<string>> CreateAsync(UserRegisterModel request, string origin);
        Task<ResponseModel<string>> CreateAsync(UserCreateModel request, string origin);
        Task UpdateAsync(UserUpdateModel request, string userId);
        Task UpdateUser(UserUpdateModel request, string userId);
    }
}
