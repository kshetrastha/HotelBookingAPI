using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;

[Table("SubCategory", Schema = "Master")]
public class ProductSubCategory : MasterEntityBase
{
    [ForeignKey("ProductCategoryId")]
    public ProductCategory ProductCategory { get; set; }
    public Guid ProductCategoryId { get; set; }
}
