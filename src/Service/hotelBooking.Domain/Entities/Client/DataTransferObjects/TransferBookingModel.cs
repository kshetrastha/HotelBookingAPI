using hotelBooking.Domain.Common.Client;
using hotelBooking.Shared.Enumerations.BookingEnumerations;

namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class TransferBookingModel : BasicSearchModel
{
    public Guid TransferDetailId { get; set; }

    public Guid From { get; set; }
    public Guid To { get; set; }
    public TimeOnly CheckInTime { get; set; }
    public double PerAdult { get; set; }
    public double PerChild { get; set; }

    public TransferPriceTypeEnum PricingType { get; set; }
    public Guid PriceTypeId { get; set; }
    public Guid? VehicleTypeId { get; set; }
    public int? VehicleCount { get; set; }

    public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
    public decimal LoyaltyPoint { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }

    public ContactPersonDetailDto ContactPerson { get; set; } = new();
}

