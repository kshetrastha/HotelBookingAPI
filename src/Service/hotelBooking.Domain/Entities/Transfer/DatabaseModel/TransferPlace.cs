using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Place", Schema = "Transfer")]
public class TransferPlace : EntityBase
{
    public string Name { get; set; }
    public string AlternativeName { get; set; }

    [ForeignKey("CityId")]
    public City City { get; set; }
    public int CityId { get; set; }
}
