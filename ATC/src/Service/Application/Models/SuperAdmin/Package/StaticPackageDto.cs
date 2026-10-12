namespace Application.Models.SuperAdmin.Package;

public class StaticPackageDto : StaticPackageCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
