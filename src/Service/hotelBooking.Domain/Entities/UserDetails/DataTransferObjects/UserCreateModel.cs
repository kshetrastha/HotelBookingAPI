using hotelBooking.Shared.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Domain.Entities.UserDetails.DataTransferObjects
{
    public class UserCreateModel
    {
        [Required]
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; } = default!;
        [Required]
        public string UserName { get; set; } = default!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Required]
        public string Organization { get; set; } = default!;
        [Required]
        public UserType UserType { get; set; } = default!;
        [Required]
        [MaxLength(16), MinLength(3)]
        public string? PhoneNumber { get; set; }
    }
}
