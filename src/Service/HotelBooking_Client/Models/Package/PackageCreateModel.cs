using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Package;

public class PackageCreateModel : BasicPackageSearchModel
{
    public Guid StaticDetailId { get; set; }
    public DateOnly CheckInDate { get; set; }

    public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
    public decimal LoyaltyPoint { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();

    public decimal TotalAmount { get; set; }

    public List<PackageRooms> RoomsSelected { get; set; }
}
