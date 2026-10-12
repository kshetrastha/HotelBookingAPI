using hotelBooking.Shared.EmailModel.Common;

namespace hotelBooking.Shared.EmailModel.Booking;
public class PackageBookingEmailModel : EmailBaseModel
{
    public string PackageName { get; set; }
    public string BookingNumber { get; set; }
    public string CheckInDate { get; set; }
    public string TotalAmount { get; set; }
    public string DiscountAmount { get; set; }
    public string AmountPaid { get; set; }
    public string BookingStatus { get; set; }
    public string PaymentStatus { get; set; }
    public string? RootPath { get; set; }
    public EmailContactPerson ContactPerson { get; set; } = new();
    public List<PackageEmailRoomSelection> RoomList { get; set; }
}

public class PackageEmailRoomSelection
{
    public string RoomType { get; set; }
    public string TotalPrice { get; set; }
    public string RoomWithPrice { get; set; }
}
