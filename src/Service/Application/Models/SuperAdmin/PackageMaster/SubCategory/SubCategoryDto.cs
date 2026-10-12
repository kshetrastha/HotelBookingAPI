using Application.Models.SuperAdmin.Master.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.PackageMaster.SubCategory;

public class SubCategoryDto : MasterDetailDto
{
    public Guid ProductCategoryId { get; set; }
    public string Category { get; set; }
    public List<SelectListItem> CategoryList { get; set; }
}
