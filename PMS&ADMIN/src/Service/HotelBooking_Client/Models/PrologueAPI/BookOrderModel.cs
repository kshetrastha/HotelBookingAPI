namespace HotelBooking_Client.Models.PrologueAPI
{
    public class BookOrderModel
    {
        public Guid Id { get;  set; }
        public string UserId { get; set; } = null!;
        public string HotelId { get; set; } = null!;
        public string BookingSource { get; set; } = null!;
        public string SelectedRoomJson { get; set; } = null!;
        public string Currency { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime CheckinDate { get; set; }
        public DateTime CheckoutDate { get; set; }

        public int BookingStatus { get; set; }
        public DateTime? BookingDate { get; set; }

        public int PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? RefundDate { get; set; }
        public decimal Surcharge { get; set; }
    }
}
