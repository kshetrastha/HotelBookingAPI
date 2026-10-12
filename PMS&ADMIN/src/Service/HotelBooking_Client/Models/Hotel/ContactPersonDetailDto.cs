using System.ComponentModel.DataAnnotations;

namespace HotelBooking_Client.Models.Hotel
{
    public class ContactPersonDetailDto
    {
        public Guid? UserId { get; set; }
        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; } = default!;
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage ="Invalid email")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone]
        [MinLength(9, ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; } = default!;
        [Required(ErrorMessage = "Address Line 1 is required.")]
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; }
        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; } = default!;


        [Required(ErrorMessage = "Country is required.")]
        public string? Country { get; set; }
        [Required(ErrorMessage = "City is required.")]
        public string? City { get; set; } 

        [Required(ErrorMessage = "Zip code is required.")]
        public string ZipCode { get; set; } = default!;
        public string? SpecialRequests { get; set; }
    }
}
