using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Domain.Entities.UserDetails.DataTransferObjects
{
    public class UserDetailsModel
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string Organization { get; set; } = default!;
        public UserType UserType { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
