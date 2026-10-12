using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FrontDesk.Enum;

public enum BookingStatusEnum
{
    [Display(Prompt = "warning")]
    [Description("Hold")]
    Hold = 1,
    [Display(Prompt = "success")]
    [Description("Confirmed")]
    Confirmed,
    [Display(Prompt = "success")]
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