namespace Application.Models.Users
{
    public class UserRoleAddUpdateModel
    {
        public Guid userId { get; set; }
        public List<UserRoleDto> UserRoles { get; set; } = new();
    }
}
