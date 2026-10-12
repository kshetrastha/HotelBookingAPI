using hotelBooking.Shared.Enumerations;
using Microsoft.AspNetCore.Identity;

namespace hotelBooking.Application.Models.Users
{
    public class ApplicationUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? Organization { get; set; }
        public bool IsActive { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageType { get; set; }
        public bool IsSuperAdmin { get; set; }
        public UserType UserType { get; set; }

        #region Need to remove and add to different schema
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        #endregion

        public Status Status { get; set; }
        public bool IsAcceptExclusiveEmail { get; set; } = default!;
    }
}
