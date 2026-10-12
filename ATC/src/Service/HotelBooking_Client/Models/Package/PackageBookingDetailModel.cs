using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Package;

public class PackageBookingDetailModel : BasicPackageSearchModel
{
    public Guid Id { get; set; }
    public string PackageName { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string BookingNumber { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();
    public List<PackageRooms> RoomList { get; set; } = new();
}
