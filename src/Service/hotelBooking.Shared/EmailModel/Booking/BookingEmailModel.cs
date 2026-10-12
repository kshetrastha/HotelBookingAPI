using hotelBooking.Shared.EmailModel.Common;

namespace hotelBooking.Shared.EmailModel.Booking
{
    public class BookingEmailModel : EmailBaseModel
    {
        public string BookingNumber { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public string TotalAmount { get; set; }
        public string DiscountAmount { get; set; }
        public string AmountPaid { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public string? RootPath { get; set; }
        public EmailContactPerson ContactPerson { get; set; } = new();
        public List<EmailRoomSelection> RoomList { get; set; }
    }
    public class EmailContactPerson
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; } = default!;
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string? SpecialRequests { get; set; } = default!;
    }
    public class EmailRoomSelection
    {
        public Guid HotelId { get; set; }
        public string? HotelName { get; set; }
        public int NoOfRoom { get; set; }
        public string RoomName { get; set; }
        public double PriceSelected { get; set; }
    }
}
