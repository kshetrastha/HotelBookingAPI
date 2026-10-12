using Application.Enum;

namespace Application.Models.SuperAdmin.Booking.Common
{
    public class BookingListDetailModel
    {
        public Guid Id { get; set; }
        public string BookingNumber { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly? CheckOutDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Message { get; set; }
        public TransactionForEnum Service { get; set; }
        public Guid ServiceId { get; set; }
        public bool IsTravelAffiliates { get; set; }
        public Guid? TenantId { get; set; }
        public string? TenantName { get; set; }
    }
}
