using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;
[Table("DetailZone ", Schema = "Transfer")]
public class TransferDetailZone : EntityBase
{
    public bool IsFromZone { get; set; }

    [ForeignKey("TransferDetailId")]
    public TransferDetail TransferDetail { get; set; }
    public Guid TransferDetailId { get; set; }

    [ForeignKey("TransferZoneId")]
    public TransferZone TransferZone { get; set; }
    public Guid TransferZoneId { get; set; }
}
