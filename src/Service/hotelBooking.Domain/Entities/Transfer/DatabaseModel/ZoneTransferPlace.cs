using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("ZonePlace", Schema = "Transfer")]
public class ZoneTransferPlace : EntityBase
{
    [ForeignKey("TransferPlaceId")]
    public TransferPlace TransferPlace { get; set; }
    public Guid TransferPlaceId { get; set; }

    [ForeignKey("TransferZoneId")]
    public TransferZone TransferZone { get; set; }
    public Guid TransferZoneId { get; set; }
}
