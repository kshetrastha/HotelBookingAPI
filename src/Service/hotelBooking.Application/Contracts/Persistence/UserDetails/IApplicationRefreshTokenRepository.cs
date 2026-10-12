using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.UserDetails
{
    public interface IApplicationRefreshTokenRepository
    {
        Task<ApplicationRefreshToken> GetRefreshToken(string userId, string token);
        void CreateToken(ApplicationRefreshToken token);
        void UpdateToken(ApplicationRefreshToken token, string existingRefreshToken);
        void InvalidateToken(string userId, string token);
    }
}
