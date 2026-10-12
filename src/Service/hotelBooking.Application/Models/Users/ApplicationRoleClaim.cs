using Microsoft.AspNetCore.Identity;

namespace hotelBooking.Application.Models.Users
{
    public class ApplicationRoleClaim : IdentityRoleClaim<string>
    {
        public string? CreatedBy { get; init; }
        public DateTime CreatedOn { get; init; }
    }
}
