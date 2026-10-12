using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
[Table("PaxRange", Schema = "Master")]
public class PaxRange : EntityBase
{
    public string Name { get; set; }
    public int From { get; set; }
    public int To { get; set; }

    [ForeignKey("VehicleTypeId")]
    public VehicleType VehicleType { get; set; }
    public Guid VehicleTypeId { get; set; }
}
