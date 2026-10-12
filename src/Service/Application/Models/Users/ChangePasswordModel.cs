using System.ComponentModel.DataAnnotations;

namespace Application.Models.Users
{
    public class ChangePasswordModel
    {
        [Required(ErrorMessage ="Old password is required.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm new password is required.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage =("Password and new password must be same."))]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
