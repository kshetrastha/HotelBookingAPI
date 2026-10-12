namespace Application.Models.SuperAdmin.Authorization.RoleModel
{
    public class RoleListDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public bool IsShowAdminSidebar { get; set; }
        public bool IsHotelUser { get; set; }
        public bool IsFrontDesk { get; set; }
        public string? Description { get; set; }
        public List<string>? Permissions { get; set; }
    }
}
