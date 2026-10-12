namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferCancellationCreateModel
{
    public DateTime? ApplyDate { get; set; }
    public int? DaysAfterBooking { get; set; }
    public int? DaysBeforeBooking { get; set; }
    public decimal Amount { get; set; }
    public int AmountType { get; set; }
    public Guid TransferDetailId { get; set; }
}
