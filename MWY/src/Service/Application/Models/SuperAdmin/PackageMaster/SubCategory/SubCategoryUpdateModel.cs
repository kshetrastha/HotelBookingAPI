using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.PackageMaster.SubCategory;

public class SubCategoryUpdateModel : MasterUpdateModel
{
    public Guid ProductCategoryId { get; set; }
}
