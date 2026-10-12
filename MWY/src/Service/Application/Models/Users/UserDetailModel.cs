using Application.Enum;

namespace Application.Models.Users
{
    public class UserDetailModel
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = default!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public UserType UserType { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string Organization { get; set; } = default!;
        public bool IsActive { get; set; } = true;


    }
}
