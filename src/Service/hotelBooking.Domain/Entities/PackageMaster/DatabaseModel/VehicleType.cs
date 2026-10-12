using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
[Table("VehicleType", Schema = "Master")]
public class VehicleType : EntityBase
{
    public string Name { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }

    [ForeignKey("ProductCategoryId")]
    public ProductCategory ProductCategory { get; set; }
    public Guid ProductCategoryId { get; set; }
    public virtual ICollection<PaxRange>? PaxRange { get; set; }
}
