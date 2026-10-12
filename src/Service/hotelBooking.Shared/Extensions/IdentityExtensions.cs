using hotelBooking.Shared.Authorization;
using System.Security.Claims;

namespace hotelBooking.Shared.Extensions
{
    public static class IdentityExtensions
    {
        public static string? GetUserId(this ClaimsPrincipal principal)
            => principal.FindFirstValue(ClaimTypes.NameIdentifier);

        public static string? GetEmail(this ClaimsPrincipal principal)
            => principal.FindFirstValue(ClaimTypes.Email);

        public static string? GetLoyaltyPoint(this ClaimsPrincipal principal)
            => principal.FindFirstValue(ClaimConstants.LoyaltyPoint);

        private static string? FindFirstValue(this ClaimsPrincipal principal, string claimType) =>
            principal is null
            ? throw new ArgumentNullException(nameof(principal))
            : principal.FindFirst(claimType)?.Value;

        public static bool IsSuperAdmin(this ClaimsPrincipal principal) => principal is null
            ? throw new ArgumentNullException(nameof(principal)) : principal.FindFirst(ClaimConstants.IsSuperAdmin)?.Value == "Y";

        public static List<string>? AssignedHotels(this ClaimsPrincipal principal) => principal is null
            ? throw new ArgumentNullException(nameof(principal)) : principal.FindFirst(ClaimConstants.AssignedHotels)?.Value.Split(',').ToList();

    }
}

