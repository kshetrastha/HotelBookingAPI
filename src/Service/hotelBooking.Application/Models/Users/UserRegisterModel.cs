using hotelBooking.Shared.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Application.Models.Users
{
    public class UserRegisterModel
    {
        [Required]
        public string FirstName { get; set; } = default!;
        public string MiddleName { get; set; } = default!;
        [Required]
        public string LastName { get; set; } = default!;
        [Required]
        public string UserName { get; set; } = default!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
        public string? Organization { get; set; } = default!;
        [Required]
        public string Password { get; set; } = default!;
        [Required]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public bool IsAcceptExclusiveEmail { get; set; } = default!;
        public UserType UserType { get; set; }
    }
}
