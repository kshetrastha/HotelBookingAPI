using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Application.Models.Authentication
{
    public record TokenResponseModel(string Token, string RefreshToken,
        DateTime RefreshTokenExpiryTime, DateTime TokenExpiryTime, string UserId, string UserName, bool IsSuperAdmin
        , UserType userType, string Roles, List<string> Permissions, List<string> Hotels, bool IsShowAdminSidebar, bool IsFrontDesk, decimal LoyaltyPoint);
}
