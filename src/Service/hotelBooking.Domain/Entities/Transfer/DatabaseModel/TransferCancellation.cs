using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Cancellation", Schema = "Transfer")]
public class TransferCancellation : EntityBase
{
    public DateTime? ApplyDate { get; set; }
    public int? DaysAfterBooking { get; set; }
    public int? DaysBeforeBooking { get; set; }
    public decimal Amount { get; set; }
    public int AmountType { get; set; } // % or $


    [ForeignKey("TransferDetailId")]
    public TransferDetail TransferDetail { get; set; }
    public Guid TransferDetailId { get; set; }
}
