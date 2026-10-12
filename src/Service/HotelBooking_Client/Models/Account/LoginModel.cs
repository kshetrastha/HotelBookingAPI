using System.ComponentModel.DataAnnotations;

namespace HotelBooking_Client.Models.Account
{
    public class LoginModel
    {
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; } // Will be userName or Email

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public string? ReturnURL { get; set; }
        public bool IsFromAdmin { get; set; } = false;

    }
}
