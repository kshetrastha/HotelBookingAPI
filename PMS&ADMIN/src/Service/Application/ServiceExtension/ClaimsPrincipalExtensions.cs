using Application.Constants;
using Application.Enum;
using System.Security.Claims;

namespace Application.ServiceExtension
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
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimTypes.Hash);
        }

        public static bool IsSuperAdmin(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.IsSuperAdmin) == "Y";
        }

        public static UserType GetUserType(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            string userType = GetClaimValueByClaimType(principal, ClaimConstants.UserType);
            return (UserType)(int.Parse(userType));
        }

        public static List<string> RoleList(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            var userRoles = GetClaimValueByClaimType(principal, ClaimConstants.Roles);
            return userRoles?.Split(',').ToList();
        }

        public static bool HasRole(this ClaimsPrincipal principal, string role)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            var roles = principal.RoleList();
            return roles.Contains(role);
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

        public static bool HasPermission(this ClaimsPrincipal principal, string permission)
        {
            if (!principal.IsSuperAdmin())
            {
                var permissions = GetClaimValueByClaimType(principal, ClaimConstants.Permission).Split(',').ToList();
                return permissions.Contains(permission);
            }
            return true;
        }

        public static List<string> HotelList(this ClaimsPrincipal principal)
        {
            var permissions = GetClaimValueByClaimType(principal, ClaimConstants.AssignedHotels)?.Split(',').ToList();
            return permissions;
        }

        public static bool IsShowAdminSidebar(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.IsShowAdminSidebar) == "Y";
        }

        public static bool IsFrontDesk(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return GetClaimValueByClaimType(principal, ClaimConstants.IsFrontDesk) == "Y";
        }

        public static int UserType(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return Convert.ToInt32(GetClaimValueByClaimType(principal, ClaimConstants.UserType));
        }

        public static bool IsUserLoggedIn(this ClaimsPrincipal principal)
        {
            return (principal.Identity.IsAuthenticated);
        }

    }
}
