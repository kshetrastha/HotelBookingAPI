using HotelBooking_Client.Enum;

namespace HotelBooking_Client.Models.UserBooking
{
    public class BookingListDetailModel
    {
        public Guid Id { get; set; }
        public string BookingNumber { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly? CheckOutDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DisplayTotalAmount { get; set; } // currency Converted
        public decimal PaidAmount { get; set; }
        public decimal DisplayPaidAmount { get; set; }// currency Converted
        public decimal DiscountAmount { get; set; }
        public decimal DisplayDiscountAmount { get; set; }// currency Converted
        public string Currency { get; set; }
        public string Message { get; set; }
        public TransactionForEnum Service { get; set; }
        public Guid ServiceId { get; set; }
    }
}
