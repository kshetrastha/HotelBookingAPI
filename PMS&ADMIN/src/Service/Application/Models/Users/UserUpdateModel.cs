namespace Application.Models.Users
{
    public class UserUpdateModel
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = default!;
        public string Organization { get; set; } = default!;
    }
}
