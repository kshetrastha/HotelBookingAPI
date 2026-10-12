using Application.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.Users
{
    public class UserCreateModel
    {
        public Guid Id { get; set; }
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
        [MaxLength(11), MinLength(9)]
        public string? PhoneNumber { get; set; }
    }
}
