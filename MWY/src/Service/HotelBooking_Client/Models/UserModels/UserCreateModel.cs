using HotelBooking_Client.Enum;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking_Client.Models.UserModels
{
    public class UserCreateModel
    {
        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; } = default!;
        public string? UserName { get; set; } = default!;
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; } = default!;
        public string? Organization { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = default!;
        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = default!;
        public string? PhoneNumber { get; set; } = string.Empty;
        public bool IsAcceptExclusiveEmail { get; set; } = default!;
        public UserType UserType { get; set; }
    }
}
