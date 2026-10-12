using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Package;

public class PackageSearchModel : BasicPackageSearchModel
{
    public Guid PackageId { get; set; }
    public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
    public decimal LoyaltyPoint { get; set; }
    public FeaturedPackageDto Detail { get; set; } = new();
    public List<StaticPriceDto> PriceList { get; set; } = new();
    public ContactPersonDetailDto ContactPerson { get; set; } = new();
    public List<PackageRooms> RoomsSelected { get; set; } = new();
    public List<CustomDictionarytype> PriceListDetails()
    {
        List<CustomDictionarytype> data = new();
        foreach (var item in PriceList.Where(x => x.Selling > 0))
        {
            data.Add(new CustomDictionarytype
            {
                Key = item.Type,
                Value = $"{item.Type}(" + item.Selling.ToString() + ")",
                Price = item.Selling.Value,
                RoomType = item.Type
            });
        }
        return data;
    }
    public decimal Amount(decimal userLoyalty)
    {
        decimal totalPrice = RoomsSelected.Sum(x => x.TotalPrice);
        if (UseLoyaltyPoint != LoyaltyDropdown.None)
        {
            if (UseLoyaltyPoint == LoyaltyDropdown.UseAll)
                totalPrice -= userLoyalty;
            else
                totalPrice -= LoyaltyPoint;

        }
        return totalPrice;
    }
}

public class CustomDictionarytype
{
    public string Key { get; set; }
    public string RoomType { get; set; }
    public string Value { get; set; }
    public decimal Price { get; set; }
}

public class PackageRooms
{
    public string RoomWithPrice { get; set; }
    public string RoomType { get; set; }
    public decimal TotalPrice { get; set; }
}
