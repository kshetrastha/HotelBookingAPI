using System.ComponentModel;

namespace HotelBooking_Client.Enum;

public enum BookingStatusEnum
{
    [Description("Hold")]
    Hold = 1,
    [Description("Confirmed")]
    Confirmed,
    [Description("Checked In")]
    CheckedIn,
    [Description("Checked Out")]
    CheckedOut,
    [Description("Cancelled")]
    Canceled
}

public enum PaymentStatusEnum
{
    [Description("Pending")]
    Pending = 1,
    [Description("Processing")]
    Processing,
    [Description("Paid")]
    Paid,
    [Description("Failed")]
    Failed
}

public enum LoyaltyDropdown
{
    [Description("None")]
    None = 1,
    [Description("Use All")]
    UseAll,
    [Description("Use Point")]
    UsePoint
}

public enum TransactionForEnum
{
    [Description("Hotel")]
    HotelBooking = 1,
    [Description("Package")]
    Package = 2,
    [Description("Transfer")]
    Transfer
}

public enum TransferPriceTypeEnum
{
    SIC = 1,
    Range = 2,
    PerService = 3
}

public enum AccommodationType
{
    Pax = 1,
    Room
}
public enum AccommodationPeriodType
{
    Night = 1,
    Stay
}
public enum TravelPrologueRoomCategory
{
    [Description("SUPERIOR ROOM")]
    Superior = 1,
    [Description("DELUXE ROOM")]
    Deluxe,
    [Description("PREMIUM ROOM")]
    Premium,
}

public enum TravelAffiliateBookingStatus
{
    [Description("Hold")]
    Hold = 1,
    [Description("Confirmed")]
    Confirmed,
    [Description("Pending Supplier Confirmation")]
    SupplierPending,
    [Description("OnRequest")]
    OnRequest,
    [Description("Cancelled")]
    Canceled,
}
public enum CregisBookingSource
{
    Hotel,
    TpHotel
}