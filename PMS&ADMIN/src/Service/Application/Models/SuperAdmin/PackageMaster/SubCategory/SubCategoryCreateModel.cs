using Application.Models.SuperAdmin.Master.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.PackageMaster.SubCategory;

public class SubCategoryCreateModel : MasterCreateModel
{
    public Guid ProductCategoryId { get; set; }
    public List<SelectListItem> CategoryList { get; set; }
}
