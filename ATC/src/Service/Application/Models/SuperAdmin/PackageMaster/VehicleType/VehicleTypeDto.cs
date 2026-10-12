using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.PackageMaster.VehicleType;

public class VehicleTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
    public Guid ProductCategoryId { get; set; }
    public string ProductCategory { get; set; }
    public List<PaxRangeDto> PaxRange { get; set; }
    public List<SelectListItem> CategoryList { get; set; }
    public bool IsActive { get; set; }
    public string ActiveClass
    {
        get
        {
            return IsActive ? "success" : "danger";
        }
    }
    public string ActiveText
    {
        get
        {
            return IsActive ? "Active" : "Inactive";
        }
    }
}
