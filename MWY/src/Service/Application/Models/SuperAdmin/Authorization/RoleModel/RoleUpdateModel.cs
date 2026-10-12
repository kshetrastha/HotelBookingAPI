namespace Application.Models.SuperAdmin.Authorization.RoleModel
{
    public class RoleUpdateModel
    {
        public List<string> Action { get; set; }
        public List<string> Resource { get; set; }
        public Dictionary<string, string> ResourceDescriptions { get; set; } 

        public RoleListDto Detail { get; set; }
    }
}
