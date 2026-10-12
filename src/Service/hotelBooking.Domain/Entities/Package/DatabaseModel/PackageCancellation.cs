using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("Cancellation", Schema = "Package")]
public class PackageCancellation : EntityBase
{
    public DateTime? ApplyDate { get; set; }
    public int? DaysAfterBooking { get; set; }
    public int? DaysBeforeBooking { get; set; }
    public decimal Amount { get; set; }
    public int AmountType { get; set; } // % or $


    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; }
    public Guid StaticDetailId { get; set; }
}
