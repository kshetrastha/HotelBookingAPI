using Application.Enum;

namespace Application.Models.SuperAdmin.Booking.UserBooking;

public class PackageBookingDetailDto
{
    public Guid Id { get; set; }
    public int? Nationality { get; set; }
    public DateOnly CheckInDate { get; set; }
    public int Room { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    public string PackageName { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string BookingNumber { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();

    public List<RequestRoomPriceModel> RoomList { get; set; } = new();
}

public class RequestRoomPriceModel
{
    public string RoomWithPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string RoomType { get; set; }
}
