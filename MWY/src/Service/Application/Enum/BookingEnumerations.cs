using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.Enum
{
    public enum BookingStatusEnum
    {
        [Display(Prompt = "warning")]
        [Description("Hold")]
        Hold = 1,
        [Display(Prompt = "success")]
        [Description("Confirmed")]
        Confirmed,
        [Display(Prompt = "primary")]
        [Description("Checked In")]
        CheckedIn,
        [Display(Prompt = "primary")]
        [Description("Checked Out")]
        CheckedOut,
        [Display(Prompt = "error")]
        [Description("Cancelled")]
        Canceled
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
        Refunded
    }


    public enum TransactionForEnum
    {
        [Description("Hotel Booking")]
        HotelBooking = 1,
        [Description("Package")]
        Package = 2,
        [Description("Transfer")]
        Transfer,
        [Description("Travel Affiliates")]
        TravelAffiliates
    }

    public enum TravelPrologueRoomCategoryEnum
    {
        Superior = 1,
        Deluxe,
        Premium,
    }
}
