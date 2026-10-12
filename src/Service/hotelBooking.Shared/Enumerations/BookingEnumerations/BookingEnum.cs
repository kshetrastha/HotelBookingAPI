using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Shared.Enumerations.BookingEnumerations;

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
    Canceled,
}

public enum PaymentStatusEnum
{
    [Display(Prompt = "warning")]
    [Description("Pending")]
    Pending = 1,
    [Display(Prompt = "primary")]
    [Description("Processing")]
    Processing,
    [Display(Prompt = "success")]
    [Description("Paid")]
    Paid,
    [Display(Prompt = "error")]
    [Description("Failed")]
    Failed,
    [Display(Prompt = "primary")]
    [Description("Deposited")]
    Deposited,
    [Display(Prompt = "warning")]
    [Description("Refunded")]
    Refunded,
    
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

public enum TransferPriceTypeEnum
{
    SIC = 1,
    Range = 2,
    PerService = 3
}

public enum DocumentTargetType
{
    ContactPerson = 1,
    UserDetail = 2,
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