using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;

namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class PackageBookingModel
{
    public Guid StaticDetailId { get; set; }
    public int? Nationality { get; set; }
    public DateOnly CheckInDate { get; set; }

    public int Room { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }

    public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
    public double LoyaltyPoint { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();

    public decimal TotalAmount { get; set; }

    public List<RequestRoomPriceModel> RoomsSelected { get; set; }
}

public class RequestRoomPriceModel
{
    public string RoomWithPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string RoomType { get; set; }
}