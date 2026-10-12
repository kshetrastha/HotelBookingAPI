namespace Application.Models.Users
{
    public class UserListDto
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool IsLocked { get; set; } = false;
        public string IsLockedText
        {
            get
            {
                return IsLocked ? "Locked" : "Active";
            }
        }
        public string IsLockedClass
        {
            get
            {
                return IsLocked ? "danger" : "success";
            }
        }

    }
}
