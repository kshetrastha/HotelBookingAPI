namespace Application.Models.SuperAdmin.Authorization.RoleModel
{
    public class PermissionUpdateModel
    {
        public string RoleId { get; set; } = default!;
        public List<string> Permissions { get; set; } = default!;
    }
}
