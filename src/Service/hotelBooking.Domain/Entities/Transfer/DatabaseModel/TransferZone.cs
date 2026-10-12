using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Zone", Schema = "Transfer")]
public class TransferZone : EntityBase
{
    public string Name { get; set; }
    public DateTimeOffset? TimeOffset { get; set; }

    [ForeignKey("CityId")]
    public City City { get; set; }
    public int CityId { get; set; }

    public virtual ICollection<ZoneTransferPlace>? PlaceList { get; set; }
}
