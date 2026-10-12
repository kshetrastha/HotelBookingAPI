namespace hotelBooking.Domain.Entities.Booking.DataTransferObjects
{
    public class LoyaltyPointDto
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string BookingNumber { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal PointUsed { get; set; }
        public decimal PointGained { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Type { get; set; }
    }
}
