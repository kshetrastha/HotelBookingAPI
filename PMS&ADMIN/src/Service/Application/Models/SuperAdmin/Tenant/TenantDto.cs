namespace Application.Models.SuperAdmin.Tenant
{
    public class TenantDto
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
    // Application/Models/SuperAdmin/GlobalSetting/Tenant/TenantsModel.cs
    public class TenantsModel
    {
        public List<TenantDto> DataList { get; set; } = new();
    }
}
