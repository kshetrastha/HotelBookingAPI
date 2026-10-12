using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;

[Table("Category", Schema = "Master")]
public class ProductCategory : MasterEntityBase
{
    public virtual ICollection<ProductSubCategory>? SubCategory { get; set; }
    public virtual ICollection<VehicleType>? VehicleType { get; set; }
}
