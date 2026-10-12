using HotelBooking_Client.Constant;
using HotelBooking_Client.Enum;
using System.Security.Claims;

namespace HotelBooking_Client.ServiceExtension
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));

            return GetClaimValueByClaimType(principal, ClaimTypes.NameIdentifier);
        }

        private static string GetClaimValueByClaimType(ClaimsPrincipal principal, string claimType)
        {
            return principal.FindFirst(claimType)?.Value;
        }

        public static string GetBearerToken(this ClaimsPrincipal principal)
        {
            if (principal == null)
                return "";
            return GetClaimValueByClaimType(principal, ClaimTypes.Hash);
        }

        public static UserType GetUserType(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            string userType = GetClaimValueByClaimType(principal, ClaimConstants.UserType);
            return (UserType)(int.Parse(userType));
        }

        public static string GetTokenExpiryTime(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.TokenExp);
        }

        public static string GetRefreshToken(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.RefreshToken);
        }

        public static string GetRefreshTokenExpiryTime(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.RefreshTokenExp);
        }

        public static string GetUserName(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimTypes.Name);
        }

        public static decimal GetLoyaltyPoint(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            var stringData = GetClaimValueByClaimType(principal, ClaimConstants.LoyaltyPoint);
            return decimal.Parse(stringData);
        }

        public static bool IsUserLoggedIn(this ClaimsPrincipal principal)
        {
            return (principal.Identity.IsAuthenticated);
        }
    }
}
