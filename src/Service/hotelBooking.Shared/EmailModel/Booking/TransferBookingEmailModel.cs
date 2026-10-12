using hotelBooking.Shared.EmailModel.Common;

namespace hotelBooking.Shared.EmailModel.Booking;

public class TransferBookingEmailModel : EmailBaseModel
{
    public string BookingNumber { get; set; }
    public string CheckInDate { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public string Time { get; set; }
    public string TotalAmount { get; set; }
    public string DiscountAmount { get; set; }
    public string AmountPaid { get; set; }
    public string BookingStatus { get; set; }
    public string PaymentStatus { get; set; }
    public string? RootPath { get; set; }
    public EmailContactPerson ContactPerson { get; set; } = new();
}
