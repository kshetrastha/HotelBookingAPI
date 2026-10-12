using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel;

[Table("DetailList", Schema = "Booking")]
public class BookingDetailList : EntityBase
{
    public decimal Amount { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    public string? PaymentRequest { get; set; }
    public string? TransactionId { get; set; } //SenangPay Transaction Id
    public string? PaymentResponse { get; set; }
    public string? TransactionFrom { get; set; }
    public string? Message { get; set; }

    [ForeignKey("BookingDetailId")]
    public BookingDetail BookingDetail { get; set; } = default!;
    public Guid BookingDetailId { get; set; }
}
