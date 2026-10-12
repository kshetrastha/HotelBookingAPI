using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("Booking", Schema = "Package")]
public class PackageBooking : EntityBase
{
    public int? Nationality { get; set; }
    public DateOnly CheckInDate { get; set; }

    public string BookingNumber { get; set; }
    public int Room { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }

    public BookingStatusEnum BookingStatus { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; } = default!;
    public Guid StaticDetailId { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DiscountAmount { get; set; }

    public string? PaymentRequest { get; set; }
    //SenangPay Transaction Id
    public string? TransactionId { get; set; }
    public string? PaymentResponse { get; set; }
    public string? TransactionFrom { get; set; }
    public string? Message { get; set; }

    public PackageContactPerson ContactPerson { get; set; }

    //public virtual ICollection<RequestRoomPrice>? RoomsSelected { get; set; }
}
