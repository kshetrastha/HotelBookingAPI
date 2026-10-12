using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Transfer;

public class TransferCheckoutModel : TransferSearchModel
{
    public Guid TransferDetailId { get; set; }

    public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
    public decimal LoyaltyPoint { get; set; }
    public ContactPersonDetailDto ContactPerson { get; set; } = new();
    public TransferListModel TransferDetail { get; set; } = new();

    public TransferPriceTypeEnum PricingType { get; set; }
    public Guid PriceTypeId { get; set; }
    public Guid? VehicleTypeId { get; set; }
    public int? VehicleCount { get; set; }

    public double PerAdult { get; set; }
    public double PerChild { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }

    public decimal Amount(decimal userLoyalty)
    {
        var amount = TotalAmount;
        if (UseLoyaltyPoint != LoyaltyDropdown.None)
        {
            if (UseLoyaltyPoint == LoyaltyDropdown.UseAll)
                amount -= userLoyalty;
            else
                amount -= LoyaltyPoint;

        }
        return amount;
    }
}
