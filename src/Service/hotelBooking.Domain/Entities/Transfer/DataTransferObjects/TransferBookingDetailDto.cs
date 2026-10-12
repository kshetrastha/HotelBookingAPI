using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;

namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferBookingDetailDto
{
    public Guid Id { get; set; }
    public string BookingNumber { get; set; }

    public DateOnly CheckInDate { get; set; }
    public int Room { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }

    public Guid From { get; set; }
    public string FromName { get; set; }
    public Guid To { get; set; }
    public string ToName { get; set; }
    public TimeOnly CheckInTime { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();
}
