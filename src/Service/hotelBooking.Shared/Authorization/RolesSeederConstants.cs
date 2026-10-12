using System.Collections.ObjectModel;

namespace hotelBooking.Shared.Authorization
{
    public static class RolesSeederConstants
    {
        public const string Admin = nameof(Admin);
        public const string Hotel = nameof(Hotel);

        public static IReadOnlyList<string> DefaultRoles { get; } = new ReadOnlyCollection<string>(new[]
        {
            Admin,
            Hotel
        });

        public static bool IsDefault(string roleName) => DefaultRoles.Any(r => r == roleName);

    }
}
