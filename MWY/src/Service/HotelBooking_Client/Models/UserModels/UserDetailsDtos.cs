using System.ComponentModel.DataAnnotations;

namespace HotelBooking_Client.Models.UserModels
{
    public class UserDetailsDtos
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        [Required(ErrorMessage = "First Name is required.")]
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        [Required(ErrorMessage = "Last Name is required.")]
        public string? LastName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email.")]
        public string Email { get; set; } = null!;
    }
}
