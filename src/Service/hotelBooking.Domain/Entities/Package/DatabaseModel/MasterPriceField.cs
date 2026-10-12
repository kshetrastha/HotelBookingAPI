using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;
[Table("MasterPriceField", Schema = "Package")]
public class MasterPriceField : EntityBase
{
    public string Name { get; set; }
    public int Order { get; set; }
}
