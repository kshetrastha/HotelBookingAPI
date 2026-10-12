using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("Destination", Schema = "Package")]
public class PackageDestination : EntityBase
{
    [ForeignKey("CityId")]
    public City City { get; set; }
    public int CityId { get; set; }

    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; }
    public Guid StaticDetailId { get; set; }
}
