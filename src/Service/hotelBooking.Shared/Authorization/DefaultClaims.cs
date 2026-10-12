namespace hotelBooking.Shared.Authorization
{
    public static class DefaultClaims
    {
        public const string Permission = "permission";
    }

    public class ClaimConstants
    {
        public const string LoyaltyPoint = nameof(LoyaltyPoint);
        public const string IsSuperAdmin = nameof(IsSuperAdmin);
        public const string AssignedHotels = nameof(AssignedHotels);
    }
}
