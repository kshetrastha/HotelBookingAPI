namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class PackageCancelationCreateModel
{
    public DateTime? ApplyDate { get; set; }
    public int? DaysAfterBooking { get; set; }
    public int? DaysBeforeBooking { get; set; }
    public decimal Amount { get; set; }
    public int AmountType { get; set; }
    public Guid StaticDetailId { get; set; }
}
