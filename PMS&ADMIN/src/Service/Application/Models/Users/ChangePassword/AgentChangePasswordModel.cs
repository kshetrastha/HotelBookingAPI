using System.ComponentModel.DataAnnotations;

namespace Application.Models.Users.ChangePassword
{
    public class AgentChangePasswordModel
    {
        public string Id { get; set; } = null!;

        [Required(ErrorMessage = "New password is required.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Confirm new password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = ("Password and  Confirm Password must be same."))]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
